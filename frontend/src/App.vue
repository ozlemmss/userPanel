<script setup>
import { ref } from 'vue'
import axios from 'axios'

const isLoginScreen = ref(true)
const isRegistrationSuccess = ref(false)
const loginForm = ref({ email: '', password: '' })
const registerForm = ref({ email: '', password: '' })
const errorMessage = ref('')

const API_URL = 'https://localhost:7095/api'

const isValidEmail = (email) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)

const handleLogin = async () => {
  errorMessage.value = ''
  if (!isValidEmail(loginForm.value.email)) return errorMessage.value = "Invalid email format."
  if (!loginForm.value.password) return errorMessage.value = "Password cannot be empty."
  
  alert("Login successful")
}

const handleRegister = async () => {
  errorMessage.value = ''
  if (!isValidEmail(registerForm.value.email)) return errorMessage.value = "Invalid email format."
  if (!registerForm.value.password) return errorMessage.value = "Password cannot be empty."
  
  try {
    const response = await axios.post(`${API_URL}/register`, {
      email: registerForm.value.email,
      password: registerForm.value.password
    })
    
    registerForm.value.email = ''
    registerForm.value.password = ''
    isRegistrationSuccess.value = true;
    
  } catch (error) {
    errorMessage.value = error.response?.data?.message || "An error occurred while connecting to the server."
  }
}

const resetToLogin = () => {
    isRegistrationSuccess.value = false;
    isLoginScreen.value = true;
    errorMessage.value = '';
}
</script>

<template>
  <div class="main-wrapper">
    <div class="panel-container">
      
      <div v-if="isRegistrationSuccess" class="success-screen">
        <div class="success-icon">✔️</div>
        <h2>Registration Successful!</h2>
        <p>Your account has been created. Please click the verification link sent to your email address to activate your account.</p>
        <button class="action-btn" @click="resetToLogin">Return to Login</button>
      </div>

      <div v-else>
        <div class="tab-buttons">
          <button :class="{ active: isLoginScreen }" @click="isLoginScreen = true; errorMessage = ''">Login</button>
          <button :class="{ active: !isLoginScreen }" @click="isLoginScreen = false; errorMessage = ''">New User</button>
        </div>

        <div v-if="errorMessage" class="error-box">{{ errorMessage }}</div>

        <div class="form-box">
          <h2>{{ isLoginScreen ? 'User Login' : 'Create New Account' }}</h2>
          
          <div v-if="isLoginScreen">
            <div class="input-group">
              <label>Email</label>
              <input type="email" v-model="loginForm.email" placeholder=" " />
            </div>
            <div class="input-group">
              <label>Password</label>
              <input type="password" v-model="loginForm.password" placeholder=" " />
            </div>
          </div>

          <div v-else>
            <div class="input-group">
              <label>Email</label>
              <input type="email" v-model="registerForm.email" placeholder=" " />
            </div>
            <div class="input-group">
              <label>Password</label>
              <input type="password" v-model="registerForm.password" placeholder=" " />
            </div>
          </div>
          
          <button class="action-btn" @click="isLoginScreen ? handleLogin() : handleRegister()">
            {{ isLoginScreen ? 'Login' : 'Register' }}
          </button>
        </div>
      </div>

    </div>
  </div>
</template>

<style scoped>
.main-wrapper { 
  display: flex; 
  justify-content: center; 
  align-items: center; 
  min-height: 100vh; 
  background: linear-gradient(135deg, #0d3b66 0%, #1e5a8c 100%); 
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
}

.panel-container { 
  width: 100%; 
  max-width: 400px; 
  background: #ffffff; 
  border-radius: 16px; 
  box-shadow: 0 15px 35px rgba(0,0,0,0.2); 
  padding: 35px 30px; 
}

.tab-buttons { 
  display: flex; 
  margin-bottom: 25px; 
  border-radius: 30px; 
  background: #f0f4f8; 
  padding: 4px; 
}
.tab-buttons button { 
  flex: 1; 
  padding: 10px; 
  border: none; 
  background: transparent; 
  color: #64748b; 
  font-weight: 600; 
  border-radius: 26px; 
  cursor: pointer; 
  transition: all 0.3s ease; 
}
.tab-buttons button.active { 
  background: #ffffff; 
  color: #0d3b66; 
  box-shadow: 0 2px 8px rgba(0,0,0,0.05); 
}

.error-box { 
  background: #fee2e2; 
  color: #dc2626; 
  padding: 10px; 
  border-radius: 8px; 
  margin-bottom: 15px; 
  text-align: center; 
  font-size: 0.9rem; 
  font-weight: 600; 
}

.form-box h2 { 
  text-align: center; 
  color: #0d3b66; 
  margin-bottom: 25px; 
  font-size: 1.4rem; 
  font-weight: 700; 
}
.input-group { 
  margin-bottom: 20px; 
}
.input-group label { 
  display: block; 
  margin-bottom: 8px; 
  font-weight: 600; 
  color: #334155; 
  font-size: 0.85rem; 
}
.input-group input { 
  width: 100%; 
  padding: 12px 15px; 
  border: 1px solid #cbd5e1; 
  border-radius: 8px; 
  box-sizing: border-box; 
  font-size: 0.95rem; 
  transition: all 0.2s; 
  background: #f8fafc; 
}
.input-group input:focus { 
  outline: none; 
  border-color: #17a2b8; 
  background: #ffffff; 
  box-shadow: 0 0 0 3px rgba(23, 162, 184, 0.1); 
}

.action-btn { 
  width: 100%; 
  padding: 14px; 
  border: none; 
  border-radius: 30px; 
  background: #17a2b8; 
  color: white; 
  font-weight: bold; 
  font-size: 1rem; 
  cursor: pointer; 
  margin-top: 10px; 
  transition: transform 0.1s, background 0.2s; 
}
.action-btn:active { 
  transform: scale(0.98); 
}
.action-btn:hover { 
  background: #138496; 
}

.success-screen {
  text-align: center;
  padding: 20px 10px;
}
.success-icon {
  font-size: 4rem;
  margin-bottom: 15px;
  color: #10b981;
}
.success-screen h2 {
  color: #0d3b66;
  margin-bottom: 15px;
  font-weight: 700;
}
.success-screen p {
  color: #64748b;
  line-height: 1.5;
  margin-bottom: 25px;
  font-size: 0.95rem;
}
</style>