<script setup>
import { ref, onMounted } from "vue"
import api from "../api/api"

const activeTab = ref("spec")

/* =========================
   DATA
========================= */

const doctors = ref([])
const specializations = ref([])
const medicines = ref([])
const statuses = ref([])
const schedule = ref([])

/* =========================
   EDIT IDS
========================= */

const editSpecId = ref(null)
const editMedId = ref(null)
const editStatusId = ref(null)
const editScheduleId = ref(null)

/* =========================
   FORMS
========================= */

const specForm = ref({ name: "", slotTime: 0 })

const medicineForm = ref({ name: "", dosage: 0, rulesOfTaking: "" })

const statusForm = ref({ name: "" })

const scheduleForm = ref({
    doctorId: "",
    dayOfWeek: 0,
    startTime: "",
    endTime: "",
    address: ""
})

const generateSlotsForm = ref({
    doctorId: "",
    startDate: "",
    endDate: ""
})

/* =========================
   LOADERS
========================= */

async function loadDoctors() {
    const r = await api.get("/user/GetAllDoctors")
    doctors.value = r.data?.value ?? []
}

async function loadSpecializations() {
    const r = await api.get("/specialization")
    specializations.value = r.data?.value ?? []
}

async function loadMedicines() {
    const r = await api.get("/medicine")
    medicines.value = r.data?.value ?? []
}

async function loadStatuses() {
    const r = await api.get("/status")
    statuses.value = r.data?.value ?? []
}

async function loadSchedule() {
    const r = await api.get("/doctor/schedule/GetAll")
    schedule.value = r.data?.value ?? []
}

/* =========================
   SLOT GENERATION
========================= */

async function generateSlots() {
    await api.post("/slots/generate", {
        doctorId: generateSlotsForm.value.doctorId,
        startDate: generateSlotsForm.value.startDate,
        endDate: generateSlotsForm.value.endDate
    })

    generateSlotsForm.value = {
        doctorId: "",
        startDate: "",
        endDate: ""
    }

    await loadSchedule()
}

/* =========================
   SPECIALIZATION CRUD
========================= */

async function saveSpec() {
    if (editSpecId.value) {
        await api.put("/specialization/Update", {
            id: editSpecId.value,
            ...specForm.value
        })
    } else {
        await api.post("/specialization/create", specForm.value)
    }

    editSpecId.value = null
    specForm.value = { name: "", slotTime: 0 }

    await loadSpecializations()
}

function editSpec(s) {
    editSpecId.value = s.id
    specForm.value = { ...s }
}

async function deleteSpec(id) {
    await api.delete("/specialization/Delete", { data: { id } })
    await loadSpecializations()
}

/* =========================
   MEDICINE CRUD
========================= */

async function saveMedicine() {
    if (editMedId.value) {
        await api.put("/medicine/Update", {
            id: editMedId.value,
            ...medicineForm.value
        })
    } else {
        await api.post("/medicine/create", medicineForm.value)
    }

    editMedId.value = null
    medicineForm.value = { name: "", dosage: 0, rulesOfTaking: "" }

    await loadMedicines()
}

function editMedicine(m) {
    editMedId.value = m.id
    medicineForm.value = { ...m }
}

async function deleteMedicine(id) {
    await api.delete("/medicine/Delete", { data: { id } })
    await loadMedicines()
}

/* =========================
   STATUS CRUD
========================= */

async function saveStatus() {
    if (editStatusId.value) {
        await api.put("/status/Update", {
            id: editStatusId.value,
            ...statusForm.value
        })
    } else {
        await api.post("/status/create", statusForm.value)
    }

    editStatusId.value = null
    statusForm.value = { name: "" }

    await loadStatuses()
}

function editStatus(s) {
    editStatusId.value = s.id
    statusForm.value = { ...s }
}

async function deleteStatus(id) {
    await api.delete("/status/Delete", { data: { id } })
    await loadStatuses()
}

/* =========================
   SCHEDULE CRUD
========================= */

async function saveSchedule() {
    if (editScheduleId.value) {
        await api.put("/doctor/schedule/update", {
            id: editScheduleId.value,
            ...scheduleForm.value
        })
    } else {
        await api.post("/doctor/schedule", scheduleForm.value)
    }

    editScheduleId.value = null
    scheduleForm.value = {
        doctorId: "",
        dayOfWeek: 0,
        startTime: "",
        endTime: "",
        address: ""
    }

    await loadSchedule()
}

function editSchedule(s) {
    editScheduleId.value = s.id
    scheduleForm.value = { ...s }
}

async function deleteSchedule(id) {
    await api.delete(`/doctor/schedule/${id}`)
    await loadSchedule()
}

/* =========================
   INIT
========================= */

onMounted(async () => {
    await Promise.all([
        loadDoctors(),
        loadSpecializations(),
        loadMedicines(),
        loadStatuses(),
        loadSchedule()
    ])
})
</script>

<template>
<div class="dashboard">

    <h1>Панель администратора</h1>

    <!-- TABS -->
    <div class="tabs">
        <button @click="activeTab='spec'" :class="{active: activeTab==='spec'}">Специализации</button>
        <button @click="activeTab='med'" :class="{active: activeTab==='med'}">Лекарства</button>
        <button @click="activeTab='status'" :class="{active: activeTab==='status'}">Статусы</button>
        <button @click="activeTab='schedule'" :class="{active: activeTab==='schedule'}">Расписание</button>
    </div>

    <!-- =========================
         SPECIALIZATION
    ========================= -->
    <div v-if="activeTab==='spec'" class="section">
        <h2>Специализации</h2>

        <div class="form">
            <input v-model="specForm.name" placeholder="Название" />
            <input v-model.number="specForm.slotTime" placeholder="Время (мин)" />
            <button @click="saveSpec">
                {{ editSpecId ? "Обновить" : "Создать" }}
            </button>
        </div>

        <div v-for="s in specializations" :key="s.id" class="card">
            <div>{{ s.name }} ({{ s.slotTime }} мин)</div>
            <div class="actions">
                <button @click="editSpec(s)">Редактировать</button>
                <button @click="deleteSpec(s.id)">Удалить</button>
            </div>
        </div>
    </div>

    <!-- =========================
         MEDICINE
    ========================= -->
    <div v-if="activeTab==='med'" class="section">
        <h2>Лекарства</h2>

        <div class="form">
            <input v-model="medicineForm.name" placeholder="Название" />
            <input v-model.number="medicineForm.dosage" placeholder="Дозировка" />
            <input v-model="medicineForm.rulesOfTaking" placeholder="Правила" />
            <button @click="saveMedicine">
                {{ editMedId ? "Обновить" : "Создать" }}
            </button>
        </div>

        <div v-for="m in medicines" :key="m.id" class="card">
            <div>{{ m.name }}</div>
            <div class="actions">
                <button @click="editMedicine(m)">Редактировать</button>
                <button @click="deleteMedicine(m.id)">Удалить</button>
            </div>
        </div>
    </div>

    <!-- =========================
         STATUS
    ========================= -->
    <div v-if="activeTab==='status'" class="section">
        <h2>Статусы</h2>

        <div class="form">
            <input v-model="statusForm.name" placeholder="Название" />
            <button @click="saveStatus">
                {{ editStatusId ? "Обновить" : "Создать" }}
            </button>
        </div>

        <div v-for="s in statuses" :key="s.id" class="card">
            <div>{{ s.name }}</div>
            <div class="actions">
                <button @click="editStatus(s)">Редактировать</button>
                <button @click="deleteStatus(s.id)">Удалить</button>
            </div>
        </div>
    </div>

    <!-- =========================
         SCHEDULE + SLOTS
    ========================= -->
    <div v-if="activeTab==='schedule'" class="section">

        <h2>Генерация слотов</h2>

        <div class="form">
            <select v-model="generateSlotsForm.doctorId">
                <option value="">Выберите врача</option>
                <option v-for="d in doctors" :key="d.id" :value="d.id">
                    {{ d.fullName }}
                </option>
            </select>

            <input type="date" v-model="generateSlotsForm.startDate" />
            <input type="date" v-model="generateSlotsForm.endDate" />

            <button @click="generateSlots">Сгенерировать</button>
        </div>

        <hr style="margin:20px 0" />

        <h2>Расписание</h2>

        <div class="form">
            <select v-model="scheduleForm.doctorId">
                <option value="">Выберите врача</option>
                <option v-for="d in doctors" :key="d.id" :value="d.id">
                    {{ d.fullName }}
                </option>
            </select>

            <input v-model.number="scheduleForm.dayOfWeek" placeholder="День недели" />
            <input type="time" v-model="scheduleForm.startTime" />
            <input type="time" v-model="scheduleForm.endTime" />
            <input v-model="scheduleForm.address" placeholder="Адрес" />

            <button @click="saveSchedule">
                {{ editScheduleId ? "Обновить" : "Создать" }}
            </button>
        </div>

        <div v-for="s in schedule" :key="s.id" class="card">
            <div>
                {{ s.doctorId }} |
                {{ s.dayOfWeek }} |
                {{ s.startTime }} - {{ s.endTime }}
            </div>

            <div class="actions">
                <button @click="editSchedule(s)">Редактировать</button>
                <button @click="deleteSchedule(s.id)">Удалить</button>
            </div>
        </div>

    </div>

</div>
</template>

<style scoped>
.dashboard {
    padding: 40px;
    background: #f5f7fb;
    min-height: 100vh;
}

.tabs {
    display: flex;
    gap: 10px;
    margin-bottom: 20px;
}

.tabs button {
    padding: 10px 15px;
    border: none;
    border-radius: 10px;
    background: #e5e7eb;
}

.tabs button.active {
    background: #2563eb;
    color: white;
}

.section {
    background: white;
    padding: 20px;
    border-radius: 15px;
    margin-bottom: 20px;
}

.form {
    display: flex;
    gap: 10px;
    flex-wrap: wrap;
}

input, select {
    padding: 10px;
    border: 1px solid #ddd;
    border-radius: 10px;
}

button {
    padding: 8px 12px;
    border: none;
    border-radius: 8px;
    background: #2563eb;
    color: white;
    cursor: pointer;
}

.card {
    display: flex;
    justify-content: space-between;
    padding: 10px;
    border: 1px solid #eee;
    border-radius: 10px;
    margin-top: 10px;
}

.actions {
    display: flex;
    gap: 10px;
}
</style>