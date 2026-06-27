<script setup>
import { ref, onMounted } from "vue"
import api from "../api/api"

const activeTab = ref("booking")

const loading = ref(false)

const specializations = ref([])
const slots = ref([])
const mySlots = ref([])

const currentPage = ref(1)
const pageSize = 10

const filters = ref({
    specializationId: ""
})

/* =========================
   SPECIALIZATIONS
========================= */

async function loadSpecializations() {
    try {
        const response = await api.get("/specialization")

        if (response.data.isSuccess) {
            specializations.value = response.data.value
        }

    } catch (error) {
        console.error(error)
        alert("Ошибка загрузки специализаций")
    }
}

/* =========================
   SLOTS (SEARCH)
========================= */

async function loadSlots() {
    try {
        loading.value = true

        const params = {
            Page: currentPage.value,
            PageSize: pageSize
        }

        if (filters.value.specializationId) {
            params.SpecializationId = filters.value.specializationId
        }

        const response = await api.get("/slots", { params })

        console.log("SLOTS RESPONSE:", response.data)

        if (response.data.isSuccess) {
            slots.value = response.data.value
        } else {
            slots.value = []
        }

    } catch (error) {
        console.error(error)
        alert("Ошибка загрузки слотов")
    } finally {
        loading.value = false
    }
}

/* =========================
   MY SLOTS (NEW FIXED PART)
========================= */

async function loadMySlots() {
    try {
        const response = await api.get("/slots/mySlots")

        if (response.data.isSuccess) {
            mySlots.value = response.data.value
        } else {
            mySlots.value = []
        }

    } catch (error) {
        console.error(error)
        alert("Ошибка загрузки ваших записей")
        mySlots.value = []
    }
}

/* =========================
   SEARCH + PAGINATION
========================= */

async function searchSlots() {
    currentPage.value = 1
    await loadSlots()
}

async function nextPage() {
    if (slots.value.length < pageSize) return
    currentPage.value++
    await loadSlots()
}

async function prevPage() {
    if (currentPage.value <= 1) return
    currentPage.value--
    await loadSlots()
}

/* =========================
   BOOK SLOT
========================= */

async function bookSlot(slotId) {
    try {
        const response = await api.post("/slots/book", { slotId })

        if (response.data?.isSuccess === false) {
            alert(response.data.errorMessage || "Ошибка записи")
            return
        }

        alert("Вы успешно записаны на прием")

        await loadSlots()
        await loadMySlots()

    } catch (error) {
        console.log("BOOK ERROR:", error.response?.data || error)

        alert(
            error.response?.data?.errorMessage ||
            "Не удалось записаться на прием"
        )
    }
}

/* =========================
   FORMAT
========================= */

function formatDateTime(dateTime) {
    return new Date(dateTime).toLocaleString("ru-RU", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit"
    })
}

/* =========================
   INIT
========================= */

onMounted(async () => {
    await loadSpecializations()
    await loadSlots()
    await loadMySlots()
})
</script>

<template>
<div class="dashboard">

    <h1>Личный кабинет пациента</h1>

    <div class="tabs">

        <button
            :class="{ active: activeTab === 'booking' }"
            @click="activeTab = 'booking'">
            Запись на прием
        </button>

        <button
            :class="{ active: activeTab === 'appointments' }"
            @click="activeTab = 'appointments'">
            Мои записи
        </button>


    </div>

    <!-- =========================
         BOOKING
    ========================= -->

    <div v-if="activeTab === 'booking'" class="section">

        <h2>Поиск свободных слотов</h2>

        <div class="filters">

            <select v-model="filters.specializationId">
                <option value="">Все специализации</option>

                <option
                    v-for="specialization in specializations"
                    :key="specialization.id"
                    :value="specialization.id">

                    {{ specialization.name }}

                </option>
            </select>

            <button class="search-btn" @click="searchSlots">
                Найти
            </button>

        </div>

        <div v-if="loading" class="loading">
            Загрузка...
        </div>

        <template v-else>

            <table class="table">

                <thead>
                <tr>
                    <th>Врач</th>
                    <th>Специализация</th>
                    <th>Время приема</th>
                    <th>Статус</th>
                    <th></th>
                </tr>
                </thead>

                <tbody>

                <tr v-for="slot in slots" :key="slot.id">

                    <td>{{ slot.doctorName }}</td>
                    <td>{{ slot.specialization }}</td>
                    <td>{{ formatDateTime(slot.timeOfStart) }}</td>

                    <td>
                        <span :class="['status', slot.status.toLowerCase()]">
                            {{ slot.status }}
                        </span>
                    </td>

                    <td>
                        <button
                            v-if="slot.status === 'Free'"
                            class="book-btn"
                            @click="bookSlot(slot.id)">
                            Записаться
                        </button>
                    </td>

                </tr>

                <tr v-if="slots.length === 0">
                    <td colspan="5" class="empty">
                        Записи не найдены
                    </td>
                </tr>

                </tbody>

            </table>

            <div class="pagination">

                <button @click="prevPage" :disabled="currentPage === 1">
                    ← Назад
                </button>

                <div class="page-info">
                    Страница {{ currentPage }}
                </div>

                <button @click="nextPage" :disabled="slots.length < pageSize">
                    Вперед →
                </button>

            </div>

        </template>

    </div>

    <!-- =========================
         MY SLOTS (NEW TAB)
    ========================= -->

    <div v-if="activeTab === 'appointments'" class="section">

        <h2>Мои записи</h2>

        <table class="table">

            <thead>
            <tr>
                <th>Врач</th>
                <th>Специализация</th>
                <th>Время приема</th>
                <th>Статус</th>
            </tr>
            </thead>

            <tbody>

            <tr v-for="slot in mySlots" :key="slot.id">

                <td>{{ slot.doctorName }}</td>
                <td>{{ slot.specialization }}</td>
                <td>{{ formatDateTime(slot.timeOfStart) }}</td>

                <td>
                    <span :class="['status', slot.status.toLowerCase()]">
                        {{ slot.status }}
                    </span>
                </td>

            </tr>

            <tr v-if="mySlots.length === 0">
                <td colspan="4" class="empty">
                    У вас пока нет записей
                </td>
            </tr>

            </tbody>

        </table>

    </div>

    <!-- =========================
         PROFILE
    ========================= -->

</div>
</template>

<style scoped>

.dashboard{
    padding:40px;
}

.tabs{
    display:flex;
    gap:10px;
    margin-bottom:25px;
}

.tabs button{
    padding:12px 20px;
    border:none;
    border-radius:10px;
    cursor:pointer;
    background:#e5e7eb;
    transition:.2s;
}

.tabs button:hover{
    background:#d1d5db;
}

.tabs button.active{
    background:#2563eb;
    color:white;
}

.section{
    background:white;
    padding:25px;
    border-radius:15px;
    box-shadow:0 4px 12px rgba(0,0,0,.08);
}

.filters{
    display:flex;
    gap:15px;
    margin-bottom:20px;
}

select{
    padding:12px;
    min-width:250px;
    border-radius:10px;
    border:1px solid #d1d5db;
}

.search-btn{
    padding:12px 20px;
    border:none;
    border-radius:10px;
    background:#2563eb;
    color:white;
    cursor:pointer;
}

.table{
    width:100%;
    border-collapse:collapse;
}

.table th{
    background:#f9fafb;
}

.table th,
.table td{
    padding:14px;
    text-align:left;
    border-bottom:1px solid #e5e7eb;
}

.book-btn{
    padding:10px 15px;
    border:none;
    border-radius:8px;
    background:#16a34a;
    color:white;
    cursor:pointer;
}

.book-btn:hover{
    background:#15803d;
}

.loading{
    font-size:18px;
}

.status{
    padding:6px 12px;
    border-radius:8px;
    font-size:14px;
    font-weight:600;
}

.status.free{
    background:#dcfce7;
    color:#166534;
}

.status.booked{
    background:#fee2e2;
    color:#991b1b;
}

.status.completed{
    background:#dbeafe;
    color:#1d4ed8;
}

.empty{
    text-align:center;
    padding:30px;
    color:#6b7280;
}

.pagination{
    margin-top:20px;
    display:flex;
    justify-content:center;
    align-items:center;
    gap:20px;
}

.pagination button{

    padding:10px 18px;

    border:none;

    border-radius:8px;

    background:#2563eb;

    color:white;

    cursor:pointer;
}

.pagination button:disabled{

    opacity:.5;

    cursor:not-allowed;
}

.page-info{

    font-weight:600;

    color:#374151;
}

</style>