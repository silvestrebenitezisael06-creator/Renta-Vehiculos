const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' })

export const moneda = (valor) => formatoMoneda.format(Number(valor ?? 0))

// "2027-01-10T00:00:00" -> "10/01/2027"
export function fecha(valor) {
  if (!valor) return ''
  const [a, m, d] = valor.slice(0, 10).split('-')
  return `${d}/${m}/${a}`
}

// "2027-01-10T00:00:00" -> "2027-01-10" (para <input type="date">)
export const soloFecha = (valor) => (valor ? valor.slice(0, 10) : '')
