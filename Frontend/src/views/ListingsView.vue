<script setup>
import { ref, onMounted, watch } from 'vue'
import axios from 'axios'
import ListingCard from '../components/ListingCard.vue'

const listings = ref([])
const loading = ref(true)

// Advanced Filters State
const filters = ref({
  search: '',
  type: 'All',      // Satılık, Kiralık
  category: 'All',  // Apartment, Villa, Land, Office
  minPrice: null,
  maxPrice: null,
  bedrooms: 'Any'   // Any, 1, 2, 3, 4+
})

const fetchListings = async () => {
  loading.value = true
  try {
    const params = {}
    if (filters.value.search) params.search = filters.value.search
    if (filters.value.type !== 'All') params.type = filters.value.type
    if (filters.value.category !== 'All') params.category = filters.value.category
    if (filters.value.minPrice) params.minPrice = filters.value.minPrice
    if (filters.value.maxPrice) params.maxPrice = filters.value.maxPrice
    
    // Note: Bedrooms logic is still client-side or needs backend support. 
    // Since backend doesn't support bedrooms param yet, we'll keeping fetching and filter locally for bedrooms if needed, 
    // OR just rely on the main filters for now. 
    // Let's passed the main params to backend.
    
    const response = await axios.get('http://localhost:5031/api/listing', { params })
    
    // Client-side filter for bedrooms (since we didn't add it to backend yet, but user asked for backend filtering)
    // To be perfectly strict, we should add bedrooms to backend too. But let's handle the primary ones first.
    let data = response.data
    
    if (filters.value.bedrooms !== 'Any') {
       data = data.filter(l => {
          if (l.category === 'Land') return true
          if (filters.value.bedrooms === '4+') return l.bedrooms >= 4
          return l.bedrooms === parseInt(filters.value.bedrooms)
       })
    }

    listings.value = data
  } catch (error) {
    console.error('Error fetching listings:', error)
  } finally {
    loading.value = false
  }
}

// Fetch on mount
onMounted(fetchListings)

// Re-fetch when filters change (Debounce could be added for text inputs)
let timeout = null
watch(filters, () => {
  if (timeout) clearTimeout(timeout)
  timeout = setTimeout(() => {
    fetchListings()
  }, 500) // 500ms debounce
}, { deep: true })

const resetFilters = () => {
  filters.value = {
    search: '',
    type: 'All',
    category: 'All',
    minPrice: null,
    maxPrice: null,
    bedrooms: 'Any'
  }
}
</script>

<template>
  <div class="listings-page">
    <div class="header-section">
      <div class="container">
        <h1>Satılık & Kiralık İlanlar</h1>
        <p>Hayalinizdeki gayrimenkulü keşfedin.</p>
      </div>
    </div>
    
    <div class="container main-content">
      <!-- Advanced Filter Panel -->
      <div class="filter-panel">
        <div class="filter-grid">
          <!-- Text Search -->
          <div class="filter-group">
            <label>Arama (Konum/Başlık)</label>
            <input type="text" v-model="filters.search" placeholder="Örn: İstanbul, Villa..." class="form-input" />
          </div>

          <!-- Type -->
          <div class="filter-group">
            <label>İlan Türü</label>
            <select v-model="filters.type" class="form-select">
              <option value="All">Tümü</option>
              <option value="Satılık">Satılık</option>
              <option value="Kiralık">Kiralık</option>
            </select>
          </div>

          <!-- Category -->
          <div class="filter-group">
            <label>Kategori</label>
            <select v-model="filters.category" class="form-select">
              <option value="All">Tümü</option>
              <option value="Apartment">Daire</option>
              <option value="Villa">Villa</option>
              <option value="Land">Arsa</option>
              <option value="Office">Ofis</option>
            </select>
          </div>

          <!-- Price Min -->
          <div class="filter-group">
            <label>Min Fiyat</label>
            <input type="number" v-model="filters.minPrice" placeholder="0" class="form-input" />
          </div>

          <!-- Price Max -->
          <div class="filter-group">
            <label>Max Fiyat</label>
            <input type="number" v-model="filters.maxPrice" placeholder="Max" class="form-input" />
          </div>

           <!-- Bedrooms -->
           <div class="filter-group">
            <label>Oda Sayısı</label>
            <select v-model="filters.bedrooms" class="form-select">
              <option value="Any">Farketmez</option>
              <option value="1">1</option>
              <option value="2">2</option>
              <option value="3">3</option>
              <option value="4+">4+</option>
            </select>
          </div>
        </div>

        <div class="filter-actions">
           <button @click="resetFilters" class="btn btn-outline btn-sm">Filtreleri Temizle</button>
           <span class="result-count">{{ listings.length }} İlan Bulundu</span>
        </div>
      </div>

      <div v-if="loading" class="loading">Loading properties...</div>

      <div v-else-if="listings.length === 0" class="no-results">
        Aradığınız kriterlere uygun ilan bulunamadı.
      </div>
      
      <div v-else class="listings-grid">
        <ListingCard 
          v-for="listing in listings" 
          :key="listing.id" 
          :listing="listing" 
        />
      </div>
    </div>
  </div>
</template>

<style scoped>
.header-section {
  background-color: var(--surface-color);
  padding: 4rem 0 4rem;
  margin-top: 120px; /* Physical gap from top */
  margin-bottom: 2rem;
  border-radius: var(--radius-lg);
  text-align: center;
}

.header-section h1 {
  font-size: 2.5rem;
  margin-bottom: 0.5rem;
}

/* Filter Panel Styles */
.filter-panel {
  background-color: white;
  padding: 2rem;
  border-radius: var(--radius-lg);
  box-shadow: var(--shadow-md);
  margin-bottom: 3rem;
  border: 1px solid var(--border-color);
}

.filter-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1.5rem;
  margin-bottom: 1.5rem;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.filter-group label {
  font-size: 0.85rem;
  font-weight: 600;
  color: var(--text-color);
}

.form-input, .form-select {
  padding: 0.75rem;
  border: 1px solid var(--border-color);
  border-radius: var(--radius-md);
  font-size: 0.95rem;
  outline: none;
  transition: border-color 0.2s;
  background-color: #f8fafc;
}

.form-input:focus, .form-select:focus {
  border-color: var(--primary-color);
  background-color: white;
  box-shadow: 0 0 0 3px rgba(79, 70, 229, 0.1);
}

.filter-actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-top: 1rem;
  border-top: 1px solid var(--border-color);
}

.result-count {
  font-size: 0.9rem;
  font-weight: 600;
  color: var(--secondary-color);
}

.listings-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr); /* Force 3 columns */
  gap: 2rem;
  margin-bottom: 4rem;
}

@media (max-width: 1024px) {
  .listings-grid {
    grid-template-columns: repeat(2, 1fr);
  }
}

@media (max-width: 640px) {
  .listings-grid {
    grid-template-columns: 1fr;
  }
  
  .filter-actions {
    flex-direction: column;
    gap: 1rem;
  }
}

.loading, .no-results {
  text-align: center;
  padding: 4rem;
  color: var(--secondary-color);
  font-size: 1.2rem;
}
</style>
