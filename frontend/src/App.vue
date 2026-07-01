<template>
  <div class="auth-container">
    <div class="auth-card">
      
      <div v-if="isLoginView">
        <div class="header">
          <h2>Hoş Geldiniz</h2>
          <p>Devam etmek için lütfen giriş yapın.</p>
        </div>

        <div v-if="message" :class="['alert-box', isError ? 'error' : 'success']">
          {{ message }}
        </div>

        <div class="form-group">
          <label>Kullanıcı Adı</label>
          <input type="text" v-model="username" placeholder="Kullanıcı adınızı girin" />
        </div>

        <div class="form-group">
          <label>Şifre <a href="#" class="forgot-password">Şifremi Unuttum?</a></label>
          <input type="password" v-model="password" placeholder="Şifrenizi girin" />
        </div>

        <div class="checkbox-group">
          <input type="checkbox" id="rememberMe" />
          <label for="rememberMe">Beni hatırla</label>
        </div>

        <div class="toggle-link">
          Hesabınız yok mu? <a href="#" @click.prevent="switchView(false)">Üye Ol</a>
        </div>

        <button class="submit-btn" @click="handleLogin">Giriş Yap →</button>
      </div>

      <div v-else>
        <div class="header">
          <h2>Kayıt Ol</h2>
          <p>Hesabınızı oluşturmak için bilgilerinizi girin.</p>
        </div>

        <div v-if="message" :class="['alert-box', isError ? 'error' : 'success']">
          {{ message }}
        </div>

        <div v-if="activationHash" class="hash-box">
          <p>Aktifleştirme Kodunuz:</p>
          <code>{{ activationHash }}</code>
          <span class="copy-hint">(Kod panoya kopyalandı.)</span>
        </div>

        <div class="form-group">
          <label>Kullanıcı Adı</label>
          <input type="text" v-model="username" placeholder="Kullanıcı adınızı girin" />
        </div>

        <div class="form-group">
          <label>Şifre</label>
          <input type="password" v-model="password" placeholder="Şifrenizi girin" />
        </div>

        <div class="toggle-link right-align">
          <a href="#" @click.prevent="switchView(true)">Giriş Yap</a>
        </div>

        <button class="submit-btn" @click="handleRegister">Kayıt Ol</button>
      </div>

    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {
      isLoginView: true,
      username: '',
      password: '',
      message: '', 
      isError: false, 
      activationHash: '', 
      apiUrl: 'https://localhost:7095/api/auth' 
    };
  },
  methods: {
    switchView(isLogin) {
      this.isLoginView = isLogin;
      this.message = '';
      this.activationHash = '';
      this.isError = false;
    },

    async handleRegister() {
      this.message = '';
      this.activationHash = '';

      if (!this.username || !this.password) {
        this.showMessage("Lütfen kullanıcı adı ve şifre girin.", true);
        return;
      }

      try {
        const response = await fetch(`${this.apiUrl}/register`, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ username: this.username, password: this.password })
        });
        
        const data = await response.json();
        
        if (response.ok) {
          this.showMessage("Kayıt başarılı. Lütfen hesabınızı aktifleştirin.", false);
          this.activationHash = data.activationHash;
          
          // Kodu kopyala
          navigator.clipboard.writeText(data.activationHash).catch(() => {});
          this.password = ''; 
        } else {
          this.showMessage(data.message || "Kayıt olurken bir hata oluştu.", true);
        }
      } catch (error) {
        this.showMessage("Sunucuya bağlanılamadı.", true);
      }
    },

    async handleLogin() {
      this.message = '';

      if (!this.username || !this.password) {
        this.showMessage("Lütfen kullanıcı adı ve şifre girin.", true);
        return;
      }

      try {
        const response = await fetch(`${this.apiUrl}/login`, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ username: this.username, password: this.password })
        });
        
        const data = await response.json();

        if (response.ok) {
          this.showMessage("Giriş Başarılı.", false);
          localStorage.setItem("jwtToken", data.token);
          
          console.log("JWT Token:", data.token);
        } else {
          this.showMessage(data.message || "Giriş başarısız.", true);
        }
      } catch (error) {
        this.showMessage("Sunucuya bağlanılamadı.", true);
      }
    },

    showMessage(text, isError) {
      this.message = text;
      this.isError = isError;
    }
  }
};
</script>

<style scoped>
.auth-container {
  display: flex;
  justify-content: center;
  align-items: center;
  height: 100vh;
  background-color: #f8f9fa;
  font-family: Arial, sans-serif;
}
.auth-card {
  background: white;
  padding: 40px;
  border-radius: 8px;
  box-shadow: 0 4px 12px rgba(0,0,0,0.1);
  width: 100%;
  max-width: 400px;
}
.header {
  text-align: center;
  margin-bottom: 20px;
}
.header h2 { margin: 0 0 10px; color: #333; }
.header p { margin: 0; color: #777; font-size: 14px; }

.alert-box {
  padding: 12px;
  border-radius: 4px;
  margin-bottom: 20px;
  text-align: center;
  font-size: 14px;
  font-weight: bold;
}
.alert-box.error {
  background-color: #fee2e2;
  color: #dc2626;
  border: 1px solid #f87171;
}
.alert-box.success {
  background-color: #dcfce7;
  color: #16a34a;
  border: 1px solid #4ade80;
}

.hash-box {
  background-color: #f1f5f9;
  border-left: 4px solid #3b82f6;
  padding: 12px;
  margin-bottom: 20px;
  border-radius: 0 4px 4px 0;
}
.hash-box p { margin: 0 0 5px 0; font-size: 13px; font-weight: bold; color: #333; }
.hash-box code { display: block; word-break: break-all; font-family: monospace; color: #2563eb; font-size: 12px; margin-bottom: 5px;}
.hash-box .copy-hint { font-size: 11px; color: #64748b; }

.form-group {
  margin-bottom: 15px;
}
.form-group label {
  display: flex;
  justify-content: space-between;
  margin-bottom: 5px;
  font-size: 14px;
  font-weight: bold;
}
.form-group input {
  width: 100%;
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  box-sizing: border-box;
}
.forgot-password {
  color: #3b82f6;
  text-decoration: none;
  font-weight: normal;
}
.checkbox-group {
  display: flex;
  align-items: center;
  margin-bottom: 20px;
  font-size: 14px;
}
.checkbox-group input { margin-right: 8px; }
.toggle-link {
  text-align: center;
  margin-bottom: 20px;
  font-size: 14px;
}
.toggle-link.right-align { text-align: right; }
.toggle-link a {
  color: #3b82f6;
  text-decoration: none;
  font-weight: bold;
}
.submit-btn {
  width: 100%;
  padding: 12px;
  background-color: #2563eb;
  color: white;
  border: none;
  border-radius: 4px;
  font-size: 16px;
  cursor: pointer;
  transition: background-color 0.3s;
}
.submit-btn:hover { background-color: #1d4ed8; }
</style>