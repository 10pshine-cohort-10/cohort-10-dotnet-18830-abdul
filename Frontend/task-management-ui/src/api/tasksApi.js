import client from './client'

/**
 * Tasks, Dashboard, Categories aur Users ki API calls.
 * Backend enums text mein leta/deta hai: "Pending" | "InProgress" | "Completed", "Low" | "Medium" | "High".
 */

/** Khaali filters bhejne ki zaroorat nahi: sirf jo bhare hue hain wohi URL mein jayein. */
function cleanParams(filters) {
  return Object.fromEntries(
    Object.entries(filters ?? {}).filter(([, value]) => value !== undefined && value !== null && value !== ''),
  )
}

export async function getTasks(filters) {
  const { data } = await client.get('/api/tasks', { params: cleanParams(filters) })
  return data
}

export async function getTask(id) {
  const { data } = await client.get(`/api/tasks/${id}`)
  return data
}

export async function createTask(task) {
  const { data } = await client.post('/api/tasks', task)
  return data
}

export async function updateTask(id, task) {
  const { data } = await client.put(`/api/tasks/${id}`, task)
  return data
}

/** Sirf status badalna: baqi fields server par jaisi hain waisi rehti hain. */
export async function updateTaskStatus(id, status) {
  const { data } = await client.patch(`/api/tasks/${id}/status`, { status })
  return data
}

export async function deleteTask(id) {
  await client.delete(`/api/tasks/${id}`)
}

export async function getDashboardSummary() {
  const { data } = await client.get('/api/dashboard/summary')
  return data
}

export async function getCategories() {
  const { data } = await client.get('/api/categories')
  return data
}

/** Sirf Admin ke liye (task assign karne ka dropdown). */
export async function getUsers() {
  const { data } = await client.get('/api/users')
  return data
}
