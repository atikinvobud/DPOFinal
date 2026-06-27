<script setup>
import { ref } from "vue"
import { useRouter } from "vue-router"
import { useAuthStore } from "../stores/authStore"
import api from "../api/api"

const router = useRouter()
const authStore = useAuthStore()

const loginValue = ref("")
const password = ref("")

// ✅ нормальная JWT декодировка (без deprecated escape)
function parseJwt(token) {
  try {
    const base64Url = token.split(".")[1]
    const base64 = base64Url.replace(/-/g, "+").replace(/_/g, "/")
    const jsonPayload = decodeURIComponent(
      atob(base64)
        .split("")
        .map((c) => "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2))
        .join("")
    )

    return JSON.parse(jsonPayload)
  } catch (e) {
    console.log("❌ JWT decode error:", e)
    return null
  }
}

async function login() {
  try {
    const response = await api.post("/auth/login", {
      login: loginValue.value,
      password: password.value
    })

    const data = response.data

    console.log("📦 FULL RESPONSE:", data)

    if (!data.isSuccess) {
      alert(data.errorMessage || "Ошибка авторизации")
      return
    }

    const token = data.value.token

    console.log("🔑 JWT TOKEN:", token)

    const payload = parseJwt(token)

    console.log("🧠 JWT PAYLOAD:", payload)

    if (!payload) {
      alert("JWT не удалось распарсить")
      return
    }

    // 🔥 DEBUG: покажи все возможные поля роли
    console.log("🎭 ROLE CHECKS:")
    console.log("role:", payload.role)
    console.log("Role:", payload.Role)
    console.log("claim role:", payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"])

    const ROLE_CLAIM =
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"

    const role = payload?.[ROLE_CLAIM]

    console.log("🎯 ROLE FROM CLAIM:", role)

    if (!role) {
      console.log("❌ ROLE NOT FOUND IN TOKEN")
      alert("Роль не найдена в JWT — смотри console")
      return
    }

    console.log("✅ FINAL ROLE:", role)

    authStore.login(
      token,
      role
    )

    // 🚀 редирект
    if (role === "Patient") router.replace("/patient")
    else if (role === "Doctor") router.replace("/doctor")
    else if (role === "Admin") router.replace("/admin")
    else router.replace("/")

  } catch (e) {
    console.log("💥 LOGIN ERROR:", e.response?.data || e)
    alert("Ошибка авторизации")
  }
}
</script>

<template>
  <div class="page">
    <div class="card">
      <h1>Вход</h1>

      <input
        v-model="loginValue"
        placeholder="Email / Login"
      />

      <input
        type="password"
        v-model="password"
        placeholder="Пароль"
      />

      <button @click="login">
        Войти
      </button>

      <RouterLink to="/register">
        Регистрация
      </RouterLink>
    </div>
  </div>
</template>

<style scoped>
.page {
  height: 100vh;
  display: flex;
  justify-content: center;
  align-items: center;
  background: linear-gradient(135deg, #2563eb, #1e40af);
}

.card {
  width: 420px;
  padding: 40px;
  border-radius: 24px;
  background: white;
  box-shadow: 0 20px 40px rgba(0,0,0,.15);
  display: flex;
  flex-direction: column;
  gap: 15px;
}

input {
  padding: 14px;
  border: 1px solid #ddd;
  border-radius: 12px;
}

button {
  padding: 14px;
  border: none;
  border-radius: 12px;
  background: #2563eb;
  color: white;
  cursor: pointer;
}
</style>