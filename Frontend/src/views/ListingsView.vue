<script setup>
import { ref, onMounted, computed } from 'vue'
import axios from 'axios'
import ListingCard from '../components/ListingCard.vue'

const listings = ref([])
const loading = ref(true)
const filter = ref('All') // All, Sale, Rent

onMounted(async () => {
  try {
    const response = await axios.get('http://localhost:5031/api/listing')
    listings.value = response.data
  } catch (error) {
    console.error('Error fetching listings:', error)
  } finally {
    loading.value = false
  }
})

const filteredListings = computed(() => {
  if (filter.value === 'All') return listings.value
  return listings.value.filter(l => l.type === filter.value)
})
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
      <!-- Filter Bar -->
      <div class="filter-bar">
        <button 
          class="btn-filter" 
          :class="{ active: filter === 'All' }"
          @click="filter = 'All'">
          Tümü
        </button>
        <button 
          class="btn-filter" 
          :class="{ active: filter === 'Satılık' }"
          @click="filter = 'Satılık'">
          Satılık
        </button>
        <button 
          class="btn-filter" 
          :class="{ active: filter === 'Kiralık' }"
          @click="filter = 'Kiralık'">
          Kiralık
        </button>
      </div>

      <div v-if="loading" class="loading">Loading properties...</div>

      <div v-else-if="filteredListings.length === 0" class="no-results">
        No properties found in this category.
      </div>
      
      <div v-else class="listings-grid">
        <ListingCard 
          v-for="listing in filteredListings" 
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
  border-radius: var(--radius-lg); /* Optional: rounded corners since it's floating now */
  text-align: center;
}

.header-section h1 {
  font-size: 2.5rem;
  margin-bottom: 0.5rem;
}

.filter-bar {
  display: flex;
  justify-content: center;
  gap: 1rem;
  margin-bottom: 3rem;
}

.btn-filter {
  padding: 0.5rem 1.5rem;
  border-radius: 2rem;
  border: 1px solid var(--border-color);
  font-weight: 500;
  transition: all 0.2s;
}

.btn-filter:hover {
  border-color: var(--primary-color);
  color: var(--primary-color);
}

.btn-filter.active {
  background-color: var(--primary-color);
  color: white;
  border-color: var(--primary-color);
}

.listings-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 2rem;
  margin-bottom: 4rem;
}

.loading, .no-results {
  text-align: center;
  padding: 4rem;
  color: var(--secondary-color);
  font-size: 1.2rem;
}
</style>
