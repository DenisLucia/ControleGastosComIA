<template>
  <div>
    <div style="margin-bottom:8px">
      <input v-if="showFilter" v-model="filterText" placeholder="Filtrar global..." @input="applyFilter" />
      <label style="margin-left:12px">Page size:</label>
      <select v-model.number="pageSize">
        <option :value="5">5</option>
        <option :value="10">10</option>
        <option :value="20">20</option>
      </select>
    </div>

    <table>
      <thead>
        <tr>
          <th v-for="col in columns" :key="col.key" @click="sortBy(col)" style="cursor: pointer;">
            {{ col.label }}
            <span v-if="sortKey === col.key">{{ sortDir === 1 ? '▲' : '▼' }}</span>
          </th>
          <th>Actions</th>
        </tr>
        <tr>
          <!-- filtros por coluna -->
          <th v-for="col in columns" :key="col.key + '-filter'">
            <input v-if="col.filter !== false" v-model="perColumnFilters[col.key]" @input="applyFilter" :placeholder="`Filtrar ${col.label}`" />
          </th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="row in pagedData" :key="row.id">
          <td v-for="col in columns" :key="col.key">{{ formatCell(row, col) }}</td>
          <td>
            <slot name="actions" :row="row"></slot>
          </td>
        </tr>
      </tbody>
    </table>
    <div style="margin-top:8px; display:flex; gap:8px; align-items:center">
      <button :disabled="(serverMode ? currentPage<=1 : currentPageLocal<=1)" @click="(serverMode ? $emit('page-change', currentPage-1) : currentPageLocal--)">Anterior</button>
      <span> Página {{ (serverMode ? currentPage : currentPageLocal) }} / {{ totalPages }} </span>
      <button :disabled="(serverMode ? currentPage>=totalPages : currentPageLocal>=totalPages)" @click="(serverMode ? $emit('page-change', currentPage+1) : currentPageLocal++)">Próxima</button>
    </div>
  </div>
</template>

<script>
/**
 * DataGrid genérico com ordenação e filtragem por coluna.
 * Props:
 *  - data: Array de objetos a serem exibidos
 *  - columns: Array de { key, label, type? }
 *  - showFilter: boolean para exibir campo de filtro global
 */
export default {
  name: 'DataGrid',
  props: {
    data: { type: Array, default: () => [] },
    columns: { type: Array, required: true },
    showFilter: { type: Boolean, default: true },
    // server-side mode: parent controls paging and sorting
    serverMode: { type: Boolean, default: false },
    totalItems: { type: Number, default: 0 },
    currentPage: { type: Number, default: 1 },
    pageSizeProp: { type: Number, default: 10 }
  },
  data() {
    return {
      internalData: [],
      sortKey: null,
      sortDir: 1,
      filterText: '',
      perColumnFilters: {},
      pageSize: 10,
      currentPageLocal: 1
    }
  },
  computed: {
    filteredData() {
      let result = [...this.internalData]

      // global filter
      if (this.filterText) {
        const t = this.filterText.toLowerCase()
        result = result.filter(row =>
          this.columns.some(col => String(row[col.key] ?? '').toLowerCase().includes(t))
        )
      }

      // per-column filters
      for (const col of this.columns) {
        const f = (this.perColumnFilters[col.key] || '').toString().toLowerCase()
        if (!f) continue
        result = result.filter(row => String(row[col.key] ?? '').toLowerCase().includes(f))
      }

      return result
    },

    pagedData() {
      if (this.serverMode) {
        // parent should pass only the current page of items in `data`
        return this.filteredData
      }
      const start = (this.currentPageLocal - 1) * this.pageSize
      return this.filteredData.slice(start, start + this.pageSize)
    },

    totalPages() {
      if (this.serverMode) return Math.max(1, Math.ceil(this.totalItems / this.pageSizeProp))
      return Math.max(1, Math.ceil(this.filteredData.length / this.pageSize))
    }
  },
  methods: {
    applyFilter() {
      // computed will react
      if (!this.serverMode && this.currentPageLocal > this.totalPages) this.currentPageLocal = this.totalPages
    },
    /**
     * Ordena pela coluna especificada. Se a mesma coluna for clicada troca a direção.
     * @param {Object} col - coluna {key,label,type}
     */
    sortBy(col) {
      if (this.serverMode) {
        if (this.sortKey === col.key) this.sortDir = -this.sortDir
        else { this.sortKey = col.key; this.sortDir = 1 }
        this.$emit('sort-change', { key: this.sortKey, dir: this.sortDir })
        return
      }

      if (this.sortKey === col.key) {
        this.sortDir = -this.sortDir
      } else {
        this.sortKey = col.key
        this.sortDir = 1
      }
      this.internalData.sort((a, b) => {
        const av = a[col.key]
        const bv = b[col.key]
        if (av == null) return 1
        if (bv == null) return -1
        if (typeof av === 'number' && typeof bv === 'number') return (av - bv) * this.sortDir
        return String(av).localeCompare(String(bv)) * this.sortDir
      })
    },
    formatCell(row, col) {
      const v = row[col.key]
      if (!v) return ''
      if (col.type === 'date') return new Date(v).toLocaleDateString()
      if (col.type === 'currency') return new Intl.NumberFormat(undefined, { style: 'currency', currency: 'USD' }).format(v)
      return v
    }
  },
  watch: {
    data: {
      immediate: true,
      handler(n) { this.internalData = [...n] }
    }
  }
}
</script>

<style scoped>
table { width: 100%; border-collapse: collapse }
th, td { padding: 8px; border: 1px solid #ddd }
th { background: #f4f4f4 }
</style>
