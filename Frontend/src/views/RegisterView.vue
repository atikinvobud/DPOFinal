<script setup>
import { ref, onMounted, watch } from "vue"
import { useRouter } from "vue-router"
import api from "../api/api"

const router = useRouter()

const form = ref({
  role: "Patient",
  email: "",
  password: "",
  repeatPassword: "",
  fullName: "",
  phoneNumber: "",
  specializationId: null
})

const specializations = ref([])

// загрузка специализаций
onMounted(async () => {
  try {
    const res = await api.get("/specialization")

    if (res.data.isSuccess) {
      specializations.value = res.data.value
    }
  } catch (e) {
    console.log("Ошибка загрузки специализаций")
  }
})

// очистка лишних полей при смене роли
watch(
  () => form.value.role,
  (role) => {
    if (role === "Patient") {
      form.value.specializationId = null
    }

    if (role === "Doctor") {
      form.value.phoneNumber = ""
    }

    if (role === "Admin") {
      form.value.phoneNumber = ""
      form.value.specializationId = null
    }
  }
)

async function register() {
  try {
    if (form.value.password !== form.value.repeatPassword) {
      alert("Пароли не совпадают")
      return
    }

    await api.post("/auth/registr", form.value)

    alert("Успешная регистрация")
    router.push("/login")

  } catch (e) {
    alert("Ошибка регистрации")
  }
}
</script>

<template>
  <div class="page">
    <div class="card">
      <h1>Регистрация</h1>

      <input v-model="form.fullName" placeholder="ФИО" />
      <input v-model="form.email" placeholder="Email" />

      <!-- Роль -->
      <select v-model="form.role">
        <option value="Patient">Пациент</option>
        <option value="Doctor">Врач</option>
        <option value="Admin">Администратор</option>
      </select>

      <!-- ТЕЛЕФОН ТОЛЬКО ДЛЯ ПАЦИЕНТА -->
      <input
        v-if="form.role === 'Patient'"
        v-model="form.phoneNumber"
        placeholder="Телефон"
      />

      <!-- СПЕЦИАЛИЗАЦИЯ ТОЛЬКО ДЛЯ ДОКТОРА -->
      <select
        v-if="form.role === 'Doctor'"
        v-model="form.specializationId"
      >
        <option disabled value="">Выберите специализацию</option>

        <option
          v-for="spec in specializations"
          :key="spec.id"
          :value="spec.id"
        >
          {{ spec.name }}
        </option>
      </select>

      <input
        type="password"
        v-model="form.password"
        placeholder="Пароль"
      />

      <input
        type="password"
        v-model="form.repeatPassword"
        placeholder="Повторите пароль"
      />

      <button @click="register">
        Зарегистрироваться
      </button>
    </div>
  </div>
</template>

<style scoped>
.page {
  min-height: 100vh;
  display: flex;
  justify-content: center;
  align-items: center;
  background: linear-gradient(135deg, #06b6d4, #2563eb);
}

.card {
  width: 500px;
  padding: 40px;
  border-radius: 24px;
  background: white;
  display: flex;
  flex-direction: column;
  gap: 15px;
}

input, select {
  padding: 14px;
  border-radius: 12px;
  border: 1px solid #ddd;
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