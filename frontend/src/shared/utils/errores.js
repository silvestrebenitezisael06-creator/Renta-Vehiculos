// Convierte cualquier error de Axios en una lista de mensajes legibles para el usuario.
export function obtenerMensajes(error) {
  if (!error.response) return ['No se pudo conectar con el servidor. Verifica que la API esté en ejecución.']

  const data = error.response.data
  if (data?.errors) return Object.values(data.errors).flat() // validaciones de DataAnnotations
  if (data?.mensaje) return [data.mensaje] // errores de negocio (ExceptionMiddleware)
  if (error.response.status === 403) return ['No tienes permisos para realizar esta acción.']
  return ['Ocurrió un error inesperado.']
}
