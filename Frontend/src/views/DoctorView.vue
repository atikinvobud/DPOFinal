<script setup>
import { ref, onMounted, computed } from "vue"
import api from "../api/api"

const activeTab = ref("appointments")

const schedule = ref([])
const slots = ref([])
const statuses = ref([])
const medicines = ref([])

const selectedPatient = ref(null)

const conclusionForms = ref({})
const statusForms = ref({})
const medicineForms = ref({})

const openedSlot = ref(null)

// 🔽 ФИЛЬТР ПО ДАТЕ
const selectedDate = ref("")

const filteredSlots = computed(() => {
    if (!selectedDate.value) return slots.value

    return slots.value.filter(slot => {
        const slotDate = new Date(slot.timeOfStart)
            .toISOString()
            .split("T")[0]

        return slotDate === selectedDate.value
    })
})

async function loadSchedule() {
    try {
        const response = await api.get("/doctor/schedule")

        if (response.data.isSuccess) {
            schedule.value = response.data.value
        }
    }
    catch (error) {
        console.error(error)
        alert("Ошибка загрузки расписания")
    }
}

async function loadSlots() {
    try {
        const response = await api.get("/slots/doctorsSlots")

        if (response.data.isSuccess) {
            slots.value = response.data.value

            response.data.value.forEach(slot => {
                conclusionForms.value[slot.id] = slot.overAll || ""
                statusForms.value[slot.id] = slot.statusdId || ""
                medicineForms.value[slot.id] = ""
            })
        }
    }
    catch (error) {
        console.error(error)
        alert("Ошибка загрузки приемов")
    }
}

async function loadStatuses() {
    try {
        const response = await api.get("/status")

        if (response.data.isSuccess) {
            statuses.value = response.data.value
        }
    }
    catch (error) {
        console.error(error)
    }
}

async function loadMedicines() {
    try {
        const response = await api.get("/medicine")

        if (response.data.isSuccess) {
            medicines.value = response.data.value
        }
    }
    catch (error) {
        console.error(error)
    }
}

async function updateStatus(slotId) {
    try {
        const response = await api.patch("/slots/status", {
            slotId,
            statusId: statusForms.value[slotId]
        })

        if (response.data.isSuccess) {
            alert("Статус обновлен")
            await loadSlots()
        }
    }
    catch (error) {
        console.error(error)
        alert("Ошибка изменения статуса")
    }
}

async function saveConclusion(slotId) {
    try {
        const response = await api.patch("/slots/conclusion", {
            slotId,
            overAll: conclusionForms.value[slotId]
        })

        if (response.data.isSuccess) {
            alert("Заключение сохранено")
        }
    }
    catch (error) {
        console.error(error)
        alert("Ошибка сохранения заключения")
    }
}

async function assignMedicine(slotId) {
    try {
        const medicineId = medicineForms.value[slotId]

        if (!medicineId) {
            alert("Выберите лекарство")
            return
        }

        const response = await api.post("/slots/medicine", {
            slotId,
            medicineId
        })

        if (response.data.isSuccess) {
            alert("Лекарство назначено")
        }
    }
    catch (error) {
        console.error(error)
        alert("Ошибка назначения лекарства")
    }
}

async function openPatient(userId) {
    try {
        const response = await api.get("/user/userInfo", {
            params: { userId }
        })

        if (response.data.isSuccess) {
            selectedPatient.value = response.data.value
        }
    }
    catch (error) {
        console.error(error)
        alert("Ошибка загрузки пациента")
    }
}

function dayName(day) {
    const days = [
        "Воскресенье",
        "Понедельник",
        "Вторник",
        "Среда",
        "Четверг",
        "Пятница",
        "Суббота"
    ]
    return days[day]
}

function formatDate(date) {
    return new Date(date).toLocaleString("ru-RU", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit"
    })
}

function toggleSlot(slotId) {
    openedSlot.value =
        openedSlot.value === slotId ? null : slotId
}

onMounted(async () => {
    await Promise.all([
        loadSchedule(),
        loadSlots(),
        loadStatuses(),
        loadMedicines()
    ])
})
</script>

<template>
<div class="dashboard">

    <h1>Кабинет врача</h1>

    <div class="tabs">
        <button
            :class="{ active: activeTab === 'appointments' }"
            @click="activeTab = 'appointments'">
            Приемы
        </button>

        <button
            :class="{ active: activeTab === 'schedule' }"
            @click="activeTab = 'schedule'">
            Расписание
        </button>
    </div>

    <!-- ПРИЕМЫ -->
    <div v-if="activeTab === 'appointments'" class="section">

        <h2>Записи пациентов</h2>

        <!-- 🔽 ФИЛЬТР -->
        <div style="margin-bottom: 15px;">
            <label>Фильтр по дате: </label>
            <input type="date" v-model="selectedDate" />
            <button @click="selectedDate = ''">
                Сбросить
            </button>
        </div>

        <div
            v-for="slot in filteredSlots"
            :key="slot.id"
            class="appointment-card">

            <div class="appointment-header">

                <div>
                    <h3>{{ slot.patientName }}</h3>
                    <p>{{ slot.specialization }}</p>
                </div>

                <div class="appointment-right">

                    <span class="status">
                        {{ slot.status }}
                    </span>

                    <button
                        class="primary-btn"
                        @click="toggleSlot(slot.id)">
                        {{
                            openedSlot === slot.id
                                ? "Скрыть"
                                : "Открыть прием"
                        }}
                    </button>

                </div>
            </div>

            <div class="appointment-info">
                <div>📅 {{ formatDate(slot.timeOfStart) }}</div>
                <div>📞 {{ slot.phoneNumber }}</div>
            </div>

            <div
                v-if="openedSlot === slot.id"
                class="appointment-body">

                <button
                    class="info-btn"
                    @click="openPatient(slot.patientId)">
                    Информация о пациенте
                </button>

                <div class="form-block">
                    <label>Новый статус</label>
                    <select v-model="statusForms[slot.id]">
                        <option
                            v-for="status in statuses"
                            :key="status.id"
                            :value="status.id">
                            {{ status.name }}
                        </option>
                    </select>

                    <button
                        class="primary-btn"
                        @click="updateStatus(slot.id)">
                        Сохранить статус
                    </button>
                </div>

                <div class="form-block">
                    <label>Заключение врача</label>
                    <textarea
                        v-model="conclusionForms[slot.id]"
                        placeholder="Введите заключение..." />

                    <button
                        class="primary-btn"
                        @click="saveConclusion(slot.id)">
                        Сохранить заключение
                    </button>
                </div>

                <div class="form-block">
                    <label>Назначить лекарство</label>

                    <select v-model="medicineForms[slot.id]">
                        <option value="">
                            Выберите лекарство
                        </option>

                        <option
                            v-for="medicine in medicines"
                            :key="medicine.id"
                            :value="medicine.id">
                            {{ medicine.name }}
                        </option>
                    </select>

                    <button
                        class="success-btn"
                        @click="assignMedicine(slot.id)">
                        Назначить
                    </button>
                </div>

            </div>
        </div>
    </div>

    <!-- РАСПИСАНИЕ -->
    <div v-if="activeTab === 'schedule'" class="section">

        <h2>Мое расписание</h2>

        <table class="table">
            <thead>
                <tr>
                    <th>День</th>
                    <th>Начало</th>
                    <th>Конец</th>
                    <th>Адрес</th>
                </tr>
            </thead>

            <tbody>
                <tr v-for="item in schedule" :key="item.dayOfWeek">
                    <td>{{ dayName(item.dayOfWeek) }}</td>
                    <td>{{ item.startTime }}</td>
                    <td>{{ item.endTime }}</td>
                    <td>{{ item.address }}</td>
                </tr>
            </tbody>
        </table>
    </div>

    <!-- МОДАЛКА -->
    <div v-if="selectedPatient" class="modal">
        <div class="modal-content">

            <h2>Информация о пациенте</h2>

            <p><b>ФИО:</b> {{ selectedPatient.fullName }}</p>
            <p><b>Email:</b> {{ selectedPatient.email }}</p>
            <p><b>Телефон:</b> {{ selectedPatient.phoneNumber }}</p>

            <button
                class="primary-btn"
                @click="selectedPatient = null">
                Закрыть
            </button>

        </div>
    </div>

</div>
</template>
<style scoped>

.dashboard{
    padding:40px;
    background:#f5f7fb;
    min-height:100vh;
}

h1{
    margin-bottom:25px;
}

.tabs{
    display:flex;
    gap:12px;
    margin-bottom:25px;
}

.tabs button{
    border:none;
    padding:12px 20px;
    border-radius:12px;
    cursor:pointer;
    background:#e5e7eb;
    transition:.2s;
}

.tabs button.active{
    background:#2563eb;
    color:white;
}

.section{
    background:white;
    padding:25px;
    border-radius:20px;
    box-shadow:0 10px 25px rgba(0,0,0,.08);
}

.appointment-card{
    border:1px solid #e5e7eb;
    border-radius:18px;
    padding:20px;
    margin-bottom:18px;
    background:white;
}

.appointment-header{
    display:flex;
    justify-content:space-between;
    align-items:center;
}

.appointment-header h3{
    margin:0;
}

.appointment-header p{
    margin-top:5px;
    color:#6b7280;
}

.appointment-right{
    display:flex;
    align-items:center;
    gap:15px;
}

.appointment-info{
    display:flex;
    gap:30px;
    margin-top:15px;
    color:#4b5563;
}

.appointment-body{
    margin-top:25px;
    padding-top:20px;
    border-top:1px solid #e5e7eb;
}

.form-block{
    display:flex;
    flex-direction:column;
    gap:10px;
    margin-top:20px;
}

textarea{
    min-height:120px;
    resize:vertical;
}

select,
textarea{
    border:1px solid #d1d5db;
    border-radius:12px;
    padding:12px;
}

.primary-btn{
    background:#2563eb;
    color:white;
    border:none;
    border-radius:12px;
    padding:12px 18px;
    cursor:pointer;
}

.success-btn{
    background:#16a34a;
    color:white;
    border:none;
    border-radius:12px;
    padding:12px 18px;
    cursor:pointer;
}

.info-btn{
    background:#6366f1;
    color:white;
    border:none;
    border-radius:12px;
    padding:12px 18px;
    cursor:pointer;
}

.status{
    background:#dbeafe;
    color:#1d4ed8;
    padding:8px 14px;
    border-radius:999px;
    font-size:14px;
    font-weight:600;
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
    border-bottom:1px solid #e5e7eb;
    text-align:left;
}

.modal{
    position:fixed;
    inset:0;
    background:rgba(0,0,0,.5);
    display:flex;
    justify-content:center;
    align-items:center;
}

.modal-content{
    width:500px;
    background:white;
    padding:30px;
    border-radius:20px;
    box-shadow:0 15px 35px rgba(0,0,0,.15);
}

</style>