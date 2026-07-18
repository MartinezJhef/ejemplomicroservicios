const API_BASE = '/api/gateway';

export async function fetchProductos() {
  const res = await fetch(`${API_BASE}/productos`);
  return res.json();
}

export async function fetchProductosPorCategoria(categoria) {
  const res = await fetch(`${API_BASE}/productos/categoria/${encodeURIComponent(categoria)}`);
  return res.json();
}

export async function fetchBuscarProductos(termino) {
  const res = await fetch(`${API_BASE}/productos/buscar?termino=${encodeURIComponent(termino)}`);
  return res.json();
}

export async function fetchProductosEstadisticas() {
  const res = await fetch(`${API_BASE}/productos/estadisticas`);
  return res.json();
}

export async function fetchProductosTop(n) {
  const res = await fetch(`${API_BASE}/productos/top/${n}`);
  return res.json();
}

export async function fetchClientes() {
  const res = await fetch(`${API_BASE}/clientes`);
  return res.json();
}

export async function fetchClientesEstadisticas() {
  const res = await fetch(`${API_BASE}/clientes/estadisticas`);
  return res.json();
}

export async function fetchPedidos() {
  const res = await fetch(`${API_BASE}/pedidos`);
  return res.json();
}

export async function fetchPedidosEstadisticas() {
  const res = await fetch(`${API_BASE}/pedidos/estadisticas`);
  return res.json();
}

export async function fetchProductosMasVendidos() {
  const res = await fetch(`${API_BASE}/pedidos/productos-mas-vendidos`);
  return res.json();
}

export async function fetchPedidoClienteCompleto(clienteId) {
  const res = await fetch(`${API_BASE}/pedidos/cliente/${clienteId}/completo`);
  return res.json();
}

export async function fetchSalud() {
  const res = await fetch(`${API_BASE}/salud`);
  return res.json();
}
