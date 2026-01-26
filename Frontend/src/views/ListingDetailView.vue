<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import axios from 'axios'

const route = useRoute()
const listing = ref(null)
const loading = ref(true)
const selectedImageIndex = ref(0)

onMounted(async () => {
  try {
    const id = route.params.id
    const response = await axios.get(`http://localhost:5031/api/listing/${id}`)
    listing.value = response.data
  } catch (error) {
    console.error('Error fetching listing details:', error)
  } finally {
    loading.value = false
  }
})

const currentImage = computed(() => {
  if (!listing.value || !listing.value.imageUrls || listing.value.imageUrls.length === 0) {
    return 'https://via.placeholder.com/800x600?text=No+Image'
  }
  return listing.value.imageUrls[selectedImageIndex.value]
})

const nextImage = () => {
  if (listing.value && listing.value.imageUrls) {
    selectedImageIndex.value = (selectedImageIndex.value + 1) % listing.value.imageUrls.length
  }
}

const prevImage = () => {
  if (listing.value && listing.value.imageUrls) {
    selectedImageIndex.value = (selectedImageIndex.value - 1 + listing.value.imageUrls.length) % listing.value.imageUrls.length
  }
}

const getTypeClass = (type) => {
  if (type === 'Satılık') return 'sale'
  if (type === 'Kiralık') return 'rent'
  return ''
}
</script>

<template>
  <div class="detail-page">
    <div class="container" v-if="loading">
      <div class="loading">Yükleniyor...</div>
    </div>

    <div class="container" v-else-if="!listing">
      <div class="error">İlan bulunamadı.</div>
    </div>

    <div class="container content-grid" v-else>
      <!-- LEFT COLUMN: Images -->
      <div class="image-gallery">
        <div class="main-image-frame">
          <img :src="currentImage" :alt="listing.title" class="main-image" />
          <div class="badge-type" :class="getTypeClass(listing.type)">{{ listing.type }}</div>
          
          <!-- Navigation Buttons -->
          <button class="nav-btn prev" @click="prevImage" v-if="listing.imageUrls.length > 1">❮</button>
          <button class="nav-btn next" @click="nextImage" v-if="listing.imageUrls.length > 1">❯</button>
        </div>
        
        <div class="thumbnail-row" v-if="listing.imageUrls && listing.imageUrls.length > 1">
          <button 
            v-for="(img, index) in listing.imageUrls" 
            :key="index"
            class="thumbnail-btn"
            :class="{ active: selectedImageIndex === index }"
            @click="selectedImageIndex = index"
          >
            <img :src="img" alt="Thumbnail" />
          </button>
        </div>
      </div>

      <!-- RIGHT COLUMN: Info -->
      <div class="info-section">
        <div class="header">
          <h1 class="title">{{ listing.title }}</h1>
          <p class="location">📍 {{ listing.location }}</p>
          <div class="price-tag">
             {{ listing.price.toLocaleString('tr-TR') }} {{ listing.currency }}
          </div>
        </div>

        <div class="features-grid">
           <!-- Basic Details -->
           <div class="feature-item">
             <span class="label">İlan Türü</span>
             <span class="value" :class="getTypeClass(listing.type)" style="color: var(--primary-color)">{{ listing.type }}</span>
           </div>
           <div class="feature-item">
             <span class="label">Kategori</span>
             <span class="value">{{ listing.category }}</span>
           </div>
           <div class="feature-item">
             <span class="label">Brüt Alan</span>
             <span class="value">{{ listing.areaSqM }} m²</span>
           </div>

           <!-- Room Info (if not Land) -->
           <div class="feature-item" v-if="listing.category !== 'Land'">
             <span class="label">Oda Sayısı</span>
             <span class="value">{{ listing.bedrooms }} + 1</span> <!-- Mocking +1 (Living Room) logic if desired, or just show bedrooms -->
           </div>
           <div class="feature-item" v-if="listing.category !== 'Land'">
             <span class="label">Banyo</span>
             <span class="value">{{ listing.bathrooms }}</span>
           </div>
           
           <!-- New Details -->
           <div class="feature-item" v-if="listing.category !== 'Land'">
             <span class="label">Bina Yaşı</span>
             <span class="value">{{ listing.buildingAge }} Yıl</span>
           </div>
           <div class="feature-item" v-if="listing.category !== 'Land'">
             <span class="label">Bulunduğu Kat</span>
             <span class="value">{{ listing.floorNumber }}. Kat</span>
           </div>
           <div class="feature-item" v-if="listing.category !== 'Land'">
             <span class="label">Isıtma Tipi</span>
             <span class="value">{{ listing.heatingType }}</span>
           </div>
           <div class="feature-item" v-if="listing.category !== 'Land'">
             <span class="label">Eşyalı</span>
             <span class="value">{{ listing.isFurnished ? 'Evet' : 'Hayır' }}</span>
           </div>

           <div class="feature-item">
             <span class="label">İlan Tarihi</span>
             <!-- Formatting Date: simple approach -->
             <span class="value">{{ new Date(listing.listingDate).toLocaleDateString('tr-TR') }}</span>
           </div>
        </div>

        <div class="description">
          <h3>Açıklama</h3>
          <p>{{ listing.description }}</p>
        </div>

        <div class="agent-box">
          <h3>İlan Sahibi</h3>
          <div class="agent-info">
             <div class="agent-avatar">👨‍💼</div>
             <div>
               <div class="agent-name">Emlak Danışmanı</div>
               <div class="agent-contact">+90 555 123 45 67</div>
             </div>
          </div>
          <button class="btn btn-primary w-full">İletişime Geç</button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.detail-page {
  padding: 4rem 0;
  margin-top: 80px; /* Spacing for fixed navbar */
  background-color: var(--bg-color);
  min-height: 80vh;
}

.content-grid {
  display: grid;
  grid-template-columns: 1.5fr 1fr; /* Left wider than right */
  gap: 3rem;
}

/* Image Gallery */
.main-image-frame {
  position: relative;
  width: 100%;
  height: 500px;
  border-radius: var(--radius-lg);
  overflow: hidden;
  box-shadow: var(--shadow-md);
  background-color: #f3f4f6;
  margin-bottom: 1rem;
}

.main-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.badge-type {
  position: absolute;
  top: 20px;
  left: 20px;
  padding: 0.5rem 1rem;
  border-radius: 30px;
  font-weight: 700;
  color: white;
  text-transform: uppercase;
}
.badge-type.sale { background-color: #ef4444; }
.badge-type.rent { background-color: #3b82f6; }

/* Navigation Buttons */
.nav-btn {
  position: absolute;
  top: 50%;
  transform: translateY(-50%);
  background-color: rgba(0, 0, 0, 0.5);
  color: white;
  border: none;
  width: 40px;
  height: 40px;
  border-radius: 50%;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.2rem;
  transition: background-color 0.2s;
  z-index: 2;
}

.nav-btn:hover {
  background-color: rgba(0, 0, 0, 0.8);
}

.nav-btn.prev { left: 20px; }
.nav-btn.next { right: 20px; }

.thumbnail-row {
  display: flex;
  flex-wrap: wrap; /* Wrap to show all images */
  gap: 1rem;
  margin-top: 1rem;
}

.thumbnail-btn {
  width: 100px;
  height: 80px;
  border-radius: var(--radius-md);
  overflow: hidden;
  border: 2px solid transparent;
  cursor: pointer;
  opacity: 0.7;
  transition: all 0.2s;
  padding: 0;
}

.thumbnail-btn.active {
  border-color: var(--primary-color);
  opacity: 1;
}

.thumbnail-btn img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

/* Right Side Info */
.info-section {
  background-color: var(--surface-color);
  padding: 2rem;
  border-radius: var(--radius-lg);
  border: 1px solid var(--border-color);
  height: fit-content;
}

.title {
  font-size: 2rem;
  margin-bottom: 0.5rem;
  line-height: 1.2;
}

.location {
  color: var(--secondary-color);
  margin-bottom: 1.5rem;
  font-size: 1.1rem;
}

.price-tag {
  font-size: 2rem;
  color: var(--primary-color);
  font-weight: 800;
  margin-bottom: 2rem;
  padding-bottom: 2rem;
  border-bottom: 1px solid var(--border-color);
}

.features-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1.5rem;
  margin-bottom: 2rem;
}

.feature-item {
  display: flex;
  flex-direction: column;
}

.feature-item .label {
  font-size: 0.85rem;
  color: var(--secondary-color);
}

.feature-item .value {
  font-size: 1.2rem;
  font-weight: 600;
}

.description {
  margin-bottom: 2rem;
  padding-bottom: 2rem;
  border-bottom: 1px solid var(--border-color);
}

.description h3 {
  font-size: 1.25rem;
  margin-bottom: 1rem;
}

.description p {
  color: var(--text-color);
  line-height: 1.6;
}

.agent-box {
  background-color: white; /* White card inside grey surface */
  padding: 2rem;
  border-radius: var(--radius-lg);
  box-shadow: var(--shadow-md);
  margin-top: 2rem;
  border: 1px solid var(--border-color);
}

.agent-box h3 {
  font-size: 1.25rem;
  margin-bottom: 1.5rem;
  color: var(--primary-color);
  font-weight: 700;
  border-bottom: 1px solid var(--border-color);
  padding-bottom: 0.5rem;
}

.agent-info {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.agent-avatar {
  width: 50px;
  height: 50px;
  background-color: #e5e7eb;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.5rem;
}

.agent-name {
  font-weight: 600;
}

.agent-contact {
  color: var(--secondary-color);
  font-size: 0.9rem;
}

.w-full {
  width: 100%;
}

@media (max-width: 1024px) {
  .content-grid {
    grid-template-columns: 1fr;
  }
}
</style>
