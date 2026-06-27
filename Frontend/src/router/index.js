import { createRouter, createWebHistory } from "vue-router"

import LoginView from "../views/LoginView.vue"
import RegisterView from "../views/RegisterView.vue"

import PatientView from "../views/PatientView.vue"
import DoctorView from "../views/DoctorView.vue"
import AdminView from "../views/AdminView.vue"

const routes = [

    {
        path: "/",
        redirect: "/login"
    },

    {
        path: "/login",
        component: LoginView
    },

    {
        path: "/register",
        component: RegisterView
    },

    {
        path: "/patient",
        component: PatientView
    },

    {
        path: "/doctor",
        component: DoctorView
    },

    {
        path: "/admin",
        component: AdminView
    }
]

const router = createRouter({
    history: createWebHistory(),
    routes
})

export default router