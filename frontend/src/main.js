import { createApp } from 'vue'
import { createRouter, createWebHistory } from 'vue-router'
import App from './App.vue'
import ExpensesList from './views/ExpensesList.vue'
import Login from './views/Login.vue'
import authService from './services/authService'

/**
 * Router com proteção de rota.
 */
const routes = [
  { path: '/', name: 'home', component: ExpensesList, meta: { requiresAuth: true } },
  { path: '/login', name: 'login', component: Login }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// Guard global para rotas protegidas
router.beforeEach((to, from, next) => {
  if (to.meta.requiresAuth && !authService.isAuthenticated()) {
    return next({ name: 'login' })
  }
  next()
})

const app = createApp(App)
app.use(router)
app.mount('#app')
