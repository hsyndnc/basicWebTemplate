<script setup>
defineProps({
  listing: {
    type: Object,
    required: true
  }
})

const getTypeClass = (type) => {
  if (type === 'Satılık') return 'sale'
  if (type === 'Kiralık') return 'rent'
  return ''
}

</script>

<template>
  <div class="listing-card">
    <div class="image-container">
      <img :src="listing.imageUrls[0]" :alt="listing.title" loading="lazy" />
      <div class="badge-type" :class="getTypeClass(listing.type)">{{ listing.type }}</div>
    </div>
    <div class="card-content">
      <div class="price">{{ listing.price.toLocaleString('tr-TR') }} {{ listing.currency }}</div>
      <h3 class="title">{{ listing.title }}</h3>
      <p class="location">📍 {{ listing.location }}</p>
      
      <div class="features">
        <span v-if="listing.category !== 'Land'">🛏️ {{ listing.bedrooms }} Bed</span>
        <span v-if="listing.category !== 'Land'">🚿 {{ listing.bathrooms }} Bath</span>
        <span>📏 {{ listing.areaSqM }}m²</span>
      </div>
      
      <div class="card-footer">
        <router-link :to="`/listings/${listing.id}`" class="btn-details">
          Detayları Gör
        </router-link>
      </div>
    </div>
  </div>
</template>

<style scoped>

.listing-card {
  background-color: #e2e8f0; /* Matched to Hero Card */
  border-radius: var(--radius-lg);
  overflow: hidden;
  box-shadow: var(--shadow-sm);
  border: 1px solid var(--border-color); /* Restore border */
  transition: transform 0.3s, box-shadow 0.3s;
  display: flex;
  flex-direction: column;
  color: var(--text-color); /* Default text */
}

.listing-card:hover {
  transform: translateY(-5px);
  box-shadow: var(--shadow-lg);
}

.image-container {
  position: relative;
  height: 200px;
  overflow: hidden;
}

.image-container img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.5s;
}

.listing-card:hover img {
  transform: scale(1.1);
}

.badge-type {
  position: absolute;
  top: 10px;
  right: 10px;
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 700;
  color: white;
  text-transform: uppercase;
}

.badge-type.sale {
  background-color: #ef4444; /* Red */
}

.badge-type.rent {
  background-color: #3b82f6; /* Blue */
}

.card-content {
  padding: 1.5rem;
  display: flex;
  flex-direction: column;
  flex-grow: 1;
}

.price {
  font-size: 1.5rem;
  font-weight: 800;
  color: var(--primary-color);
  margin-bottom: 0.5rem;
}

.title {
  font-size: 1.1rem;
  font-weight: 600;
  margin-bottom: 0.5rem;
  line-height: 1.4;
  color: var(--text-color);
}

.location {
  font-size: 0.9rem;
  color: var(--secondary-color);
  margin-bottom: 1rem;
}

.features {
  display: flex;
  gap: 1rem;
  font-size: 0.85rem;
  color: var(--secondary-color);
  margin-bottom: 1.5rem;
  padding-bottom: 1rem;
  border-bottom: 1px solid var(--border-color);
}

.card-footer {
  margin-top: auto;
}

.btn-details {
  display: block;
  text-align: center;
  width: 100%;
  padding: 0.75rem;
  background-color: var(--primary-color); /* Solid Fill */
  color: white; /* White Text */
  border: none;
  border-radius: var(--radius-md);
  font-weight: 600;
  transition: all 0.2s;
  text-decoration: none;
  box-shadow: 0 4px 6px -1px rgba(79, 70, 229, 0.2); /* Soft shadow */
}

.btn-details:hover {
  background-color: var(--primary-hover); /* Darker on hover */
  transform: translateY(-2px);
  box-shadow: 0 10px 15px -3px rgba(79, 70, 229, 0.4);
}
</style>
