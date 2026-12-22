import { ref } from 'vue'
import { obtenerMensajes } from '../utils/errores'

/**
 * Lógica reutilizable para pantallas CRUD: listado, modal de crear/editar y confirmación de borrado.
 * @param servicio  objeto con listar / crear / actualizar / eliminar
 * @param vacio     valores iniciales del formulario
 */
export function useCrud(servicio, vacio) {
  const items = ref([])
  const cargando = ref(false)
  const errorLista = ref('')

  const modalAbierto = ref(false)
  const editandoId = ref(null)
  const form = ref({ ...vacio })
  const errores = ref([])
  const guardando = ref(false)

  const aEliminar = ref(null)
  const errorEliminar = ref('')
  const mensaje = ref('')

  function avisar(texto) {
    mensaje.value = texto
    setTimeout(() => (mensaje.value = ''), 3500)
  }

  async function cargar() {
    cargando.value = true
    errorLista.value = ''
    try {
      items.value = await servicio.listar()
    } catch (e) {
      errorLista.value = obtenerMensajes(e).join(' ')
    } finally {
      cargando.value = false
    }
  }

  function nuevo() {
    editandoId.value = null
    form.value = { ...vacio }
    errores.value = []
    modalAbierto.value = true
  }

  function editar(item, ajustar) {
    editandoId.value = item.id
    const base = {}
    for (const clave of Object.keys(vacio)) base[clave] = item[clave] ?? vacio[clave]
    form.value = ajustar ? ajustar(base) : base
    errores.value = []
    modalAbierto.value = true
  }

  async function guardar(preparar) {
    errores.value = []
    guardando.value = true
    try {
      const datos = preparar ? preparar({ ...form.value }) : { ...form.value }
      if (editandoId.value) {
        await servicio.actualizar(editandoId.value, datos)
        avisar('Registro actualizado correctamente.')
      } else {
        await servicio.crear(datos)
        avisar('Registro creado correctamente.')
      }
      modalAbierto.value = false
      await cargar()
    } catch (e) {
      errores.value = obtenerMensajes(e)
    } finally {
      guardando.value = false
    }
  }

  function pedirEliminar(item) {
    errorEliminar.value = ''
    aEliminar.value = item
  }

  async function confirmarEliminar() {
    try {
      await servicio.eliminar(aEliminar.value.id)
      aEliminar.value = null
      avisar('Registro eliminado correctamente.')
      await cargar()
    } catch (e) {
      errorEliminar.value = obtenerMensajes(e).join(' ')
    }
  }

  return {
    items, cargando, errorLista, modalAbierto, editandoId, form, errores, guardando,
    aEliminar, errorEliminar, mensaje,
    cargar, nuevo, editar, guardar, pedirEliminar, confirmarEliminar
  }
}
