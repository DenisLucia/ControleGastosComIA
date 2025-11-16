<template>
  <div v-if="visible" class="modal-backdrop">
    <div class="modal">
      <h3>{{ isEdit ? 'Editar Despesa' : 'Nova Despesa' }}</h3>
      <form @submit.prevent="submit">
        <div>
          <label>Descrição</label>
          <input v-model="local.description" required />
        </div>
        <div>
          <label>Data</label>
          <input type="date" v-model="dateValue" required />
        </div>
        <div>
          <label>Valor</label>
          <input type="number" step="0.01" v-model.number="local.amount" required />
        </div>
        <div>
          <label>Categoria</label>
          <select v-model.number="local.categoryId">
            <option value="">-- selecione --</option>
            <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
          </select>
        </div>
        <div>
          <label>Pago</label>
          <input type="checkbox" v-model="local.isPaid" />
        </div>
        <div style="margin-top:8px">
          <button type="submit">Salvar</button>
          <button type="button" @click="$emit('close')">Cancelar</button>
        </div>
      </form>

      <!-- Errors modal -->
      <div v-if="errors.length" class="errors">
        <h4>Erros</h4>
        <ul>
          <li v-for="(e, idx) in errors" :key="idx">{{ e }}</li>
        </ul>
        <button @click="errors = []">Fechar</button>
      </div>
    </div>
  </div>
</template>

<script>
/**
 * Modal simples para criar/editar despesas com validação básica.
 * Props:
 *  - visible: boolean
 *  - expense: objeto despesa (opcional)
 */
export default {
  name: 'ExpenseFormModal',
  props: {
    visible: { type: Boolean, default: false },
    expense: { type: Object, default: null }
    ,
    serverErrors: { type: Array, default: () => [] }
  },
  emits: ['close', 'save'],
  data() {
    return {
      local: {
        id: null,
        description: '',
        date: null,
        amount: 0,
        categoryId: null,
        isPaid: false,
        isRecurring: false
      },
      categories: [],
      errors: []
    }
  },
  computed: {
    isEdit() { return !!this.local && !!this.local.id },
    dateValue: {
      get() {
        if (!this.local.date) return ''
        const d = new Date(this.local.date)
        const yyyy = d.getFullYear()
        const mm = String(d.getMonth()+1).padStart(2,'0')
        const dd = String(d.getDate()).padStart(2,'0')
        return `${yyyy}-${mm}-${dd}`
      },
      set(val) {
        this.local.date = val ? new Date(val).toISOString() : null
      }
    }
  },
  watch: {
    expense: {
      immediate: true,
      handler(n) {
        if (n) {
          // map incoming DTO which may contain categoryId
          this.local = { ...n, categoryId: n.categoryId ?? null, isPaid: n.isPaid ?? false, isRecurring: n.isRecurring ?? false }
        } else {
          this.local = { id: null, description: '', date: null, amount: 0, categoryId: null, isPaid: false, isRecurring: false }
        }
      }
    }
    ,
    visible: {
      immediate: true,
      handler(v) {
        if (v) this.loadCategories()
      }
    }
    ,
    serverErrors: {
      immediate: true,
      handler(v) {
        if (v && v.length) this.errors = [...v]
      }
    }
  },
  methods: {
    async loadCategories() {
      try {
        const svc = await import('../services/expenseService')
        this.categories = await svc.getCategories()
      } catch (err) {
        console.error('Erro ao carregar categorias', err)
      }
    },
    submit() {
      this.errors = []
      if (!this.local.description || !this.local.description.trim()) this.errors.push('Descrição é obrigatória')
      if (!this.local.date) this.errors.push('Data é obrigatória')
      if (!this.local.amount || this.local.amount <= 0) this.errors.push('Valor deve ser maior que zero')
      if (!this.local.categoryId || this.local.categoryId <= 0) this.errors.push('Categoria é obrigatória')

      if (this.errors.length) return

      // assemble payload expected by API
      const payload = {
        id: this.local.id,
        description: this.local.description,
        date: this.local.date,
        amount: this.local.amount,
        categoryId: this.local.categoryId,
        isPaid: this.local.isPaid,
        isRecurring: this.local.isRecurring
      }

      this.$emit('save', payload)
    }
  }
}
</script>

<style scoped>
.modal-backdrop { position: fixed; left:0;top:0;right:0;bottom:0; background: rgba(0,0,0,0.4); display:flex; align-items:center; justify-content:center }
.modal { background:#fff; padding:16px; border-radius:6px; width: 420px }
.modal input[type="date"], .modal input[type="number"], .modal input { width:100% }
.errors { background:#fee; padding:8px; margin-top:12px }
</style>
