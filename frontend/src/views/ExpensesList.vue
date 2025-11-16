<template>
  <div>
    <h2>Despesas</h2>
    <div style="margin-bottom:8px">
      <button @click="openCreate">Nova Despesa</button>
      <button @click="logout" style="margin-left:8px">Logout</button>
    </div>

    <DataGrid :data="expenses" :columns="columns" :serverMode="true" :totalItems="totalItems" :currentPage="page" :pageSizeProp="pageSize" @page-change="onPageChange" @sort-change="onSortChange">
      <template #actions="{ row }">
        <button @click="openEdit(row)">Editar</button>
        <button @click="remove(row)">Remover</button>
      </template>
    </DataGrid>

  <ExpenseFormModal :visible="showModal" :expense="selected" :serverErrors="serverErrors" @close="closeModal" @save="onSave" />
  </div>
</template>

<script>
import DataGrid from '../components/DataGrid.vue'
import ExpenseFormModal from '../components/ExpenseFormModal.vue'
import { getExpensesByUser, deleteExpense, createExpense, updateExpense } from '../services/expenseService'
import authService from '../services/authService'

/**
 * View que exibe a lista de despesas usando o DataGrid.
 */
export default {
  name: 'ExpensesList',
  components: { DataGrid, ExpenseFormModal },
  data() {
    return {
      expenses: [],
      columns: [
        { key: 'date', label: 'Data', type: 'date' },
        { key: 'description', label: 'Descrição' },
        { key: 'amount', label: 'Valor', type: 'currency' },
        { key: 'categoryName', label: 'Categoria' },
        { key: 'isPaid', label: 'Pago' }
      ],
      showModal: false,
      selected: null,
      serverErrors: [],
      // server paging state
      page: 1,
      pageSize: 10,
      totalItems: 0,
      sortKey: null,
      sortDir: 1
    }
  },
  async created() {
    await this.loadPagedExpenses()
  },
  methods: {
    /**
     * Carrega despesas do backend para o usuário autenticado.
     */
    async loadPagedExpenses() {
      try {
        const res = await getPagedExpenses(this.page, this.pageSize, this.sortKey, this.sortDir === 1, null)
        this.expenses = res.items
        this.totalItems = res.total
      } catch (err) {
        console.error('Falha ao carregar despesas', err)
      }
    },
    openCreate() {
      this.selected = null
      this.showModal = true
    },
    openEdit(row) {
      this.selected = { ...row }
      this.showModal = true
    },
    closeModal() {
      this.showModal = false
    },
    async onSave(expense) {
      try {
        if (expense.id) {
          await updateExpense(expense)
        } else {
          await createExpense(expense)
        }
        this.serverErrors = []
        this.showModal = false
        await this.loadPagedExpenses()
      } catch (err) {
        console.error('Falha ao salvar despesa', err)
        // try to read aggregated errors from API
        if (err.response && err.response.data && err.response.data.errors) {
          this.serverErrors = err.response.data.errors
        } else {
          this.serverErrors = ['Erro desconhecido ao salvar despesa.']
        }
        // keep modal open and pass errors
      }
    },
    async remove(row) {
      if (!confirm('Confirma remoção?')) return
      try {
        await deleteExpense(row.id)
        await this.loadPagedExpenses()
      } catch (err) {
        console.error('Falha ao remover', err)
      }
    },
    // handlers for DataGrid server mode
    async onPageChange(newPage) {
      this.page = newPage
      await this.loadPagedExpenses()
    },
    async onSortChange({ key, dir }) {
      this.sortKey = key
      this.sortDir = dir
      await this.loadPagedExpenses()
    },
    logout() {
      authService.clearToken()
      window.location.href = '/login'
    }
  }
}
</script>

<style scoped>
h2 { margin-bottom: 12px }
</style>
