import http from './http'

// Fábrica de servicios REST: evita repetir el mismo código en cada módulo.
export const crudService = (recurso) => ({
  listar: (params) => http.get(`/${recurso}`, { params }).then((r) => r.data),
  crear: (datos) => http.post(`/${recurso}`, datos).then((r) => r.data),
  actualizar: (id, datos) => http.put(`/${recurso}/${id}`, datos).then((r) => r.data),
  eliminar: (id) => http.delete(`/${recurso}/${id}`)
})
