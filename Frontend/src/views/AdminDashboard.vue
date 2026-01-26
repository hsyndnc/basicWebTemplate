<script setup>
import { useRouter } from 'vue-router'

const router = useRouter()
const adminUser = localStorage.getItem('adminUser')

const logout = () => {
    localStorage.removeItem('adminToken')
    localStorage.removeItem('adminUser')
    router.push('/login')
}
</script>

<template>
  <div class="admin-dashboard">
    <div class="container">
      <div class="dashboard-header">
        <h1>Yönetici Paneli</h1>
        <div class="user-info">
          <span>Merhaba, {{ adminUser }}</span>
          <button @click="logout" class="btn btn-sm btn-outline-danger">Çıkış Yap</button>
        </div>
      </div>
      
      <div class="dashboard-content">
        <p>İlanların listesi buraya gelecek...</p>
      </div>
    </div>
  </div>
</template>

<style scoped>
.admin-dashboard {
  padding-top: 100px;
  min-height: 80vh;
}

.dashboard-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 2rem;
  padding-bottom: 1rem;
  border-bottom: 1px solid var(--border-color);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.btn-outline-danger {
  color: #ef4444;
  border: 1px solid #ef4444;
  background: transparent;
  padding: 0.5rem 1rem;
  border-radius: var(--radius-md);
  cursor: pointer;
}

.btn-outline-danger:hover {
  background: #ef4444;
  color: white;
}
</style>
