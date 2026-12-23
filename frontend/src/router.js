import { createRouter, createWebHistory } from 'vue-router'
import LicenseRequestList from './pages/LicenseRequestList.vue'
import LicenseRequestNew from './pages/LicenseRequestNew.vue'
import Login from './pages/Login.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: LicenseRequestList },
    { path: '/new', component: LicenseRequestNew },
    { path: '/login', component: Login }
  ]
})
