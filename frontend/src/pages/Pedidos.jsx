import { useState, useEffect } from 'react';
import DataTable from '../components/DataTable';
import { fetchPedidos, fetchPedidosEstadisticas, fetchProductosMasVendidos, fetchPedidoClienteCompleto } from '../services/api';

export default function Pedidos() {
  const [pedidos, setPedidos] = useState([]);
  const [stats, setStats] = useState(null);
  const [masVendidos, setMasVendidos] = useState([]);
  const [clienteInfo, setClienteInfo] = useState(null);
  const [selectedClienteId, setSelectedClienteId] = useState('');
  const [expandedPedido, setExpandedPedido] = useState(null);
  const [loading, setLoading] = useState(true);
  const [loadingCliente, setLoadingCliente] = useState(false);

  useEffect(() => {
    async function loadData() {
      try {
        const [pedidosData, statsData, vendidosData] = await Promise.all([
          fetchPedidos(),
          fetchPedidosEstadisticas(),
          fetchProductosMasVendidos()
        ]);
        setPedidos(pedidosData);
        setStats(statsData);
        setMasVendidos(vendidosData);
      } catch (err) {
        console.error('Error cargando pedidos:', err);
      } finally {
        setLoading(false);
      }
    }
    loadData();
  }, []);

  const handleBuscarCliente = async () => {
    if (!selectedClienteId) return;
    setLoadingCliente(true);
    try {
      const data = await fetchPedidoClienteCompleto(selectedClienteId);
      setClienteInfo(data);
    } catch (err) {
      console.error('Error:', err);
    } finally {
      setLoadingCliente(false);
    }
  };

  const estadoIcon = (estado) => {
    switch (estado) {
      case 'Entregado': return '✅';
      case 'Enviado': return '📦';
      case 'Pendiente': return '⏳';
      case 'Cancelado': return '❌';
      default: return '📋';
    }
  };

  if (loading) return <div className="page-loader"><div className="spinner" /><p>Cargando pedidos...</p></div>;

  return (
    <div className="page pedidos-page">
      <div className="page-header">
        <h1>🛒 Pedidos</h1>
        <p className="page-subtitle">Pedidos, ventas y comunicación inter-servicios</p>
      </div>

      {/* Tabla de pedidos */}
      <section className="section">
        <h2 className="section-title">
          Listado de Pedidos
          <span className="count-badge">{pedidos.length} pedidos</span>
        </h2>
        <div className="pedidos-list">
          {pedidos.map((pedido) => (
            <div key={pedido.id} className="pedido-card">
              <div className="pedido-card__header" onClick={() => setExpandedPedido(expandedPedido === pedido.id ? null : pedido.id)}>
                <div className="pedido-card__left">
                  <span className="pedido-card__id">Pedido #{pedido.id}</span>
                  <span className="pedido-card__cliente">{pedido.nombreCliente}</span>
                </div>
                <div className="pedido-card__right">
                  <span className={`pedido-card__estado estado--${pedido.estado.toLowerCase()}`}>
                    {estadoIcon(pedido.estado)} {pedido.estado}
                  </span>
                  <span className="pedido-card__total">${pedido.total.toFixed(2)}</span>
                  <span className="pedido-card__fecha">{new Date(pedido.fecha).toLocaleDateString('es-MX')}</span>
                  <span className="pedido-card__expand">{expandedPedido === pedido.id ? '▲' : '▼'}</span>
                </div>
              </div>
              {expandedPedido === pedido.id && (
                <div className="pedido-card__details">
                  <h4>Detalle del Pedido <span className="linq-badge">EF Core Include (JOIN)</span></h4>
                  <DataTable
                    columns={[
                      { header: 'Producto', accessor: 'nombreProducto', render: (r) => <strong>{r.nombreProducto}</strong> },
                      { header: 'Cantidad', accessor: 'cantidad' },
                      { header: 'Precio Unit.', render: (r) => `$${r.precioUnitario.toFixed(2)}` },
                      { header: 'Subtotal', render: (r) => <strong>${r.subtotal.toFixed(2)}</strong> },
                    ]}
                    data={pedido.detalles}
                  />
                </div>
              )}
            </div>
          ))}
        </div>
      </section>

      {/* Productos más vendidos */}
      <section className="section">
        <h2 className="section-title">
          Productos Más Vendidos
          <span className="linq-badge">LINQ SelectMany + GroupBy</span>
        </h2>
        <div className="vendidos-grid">
          {masVendidos.map((p, i) => (
            <div key={i} className="vendido-card">
              <span className="vendido-card__rank">#{i + 1}</span>
              <div className="vendido-card__info">
                <span className="vendido-card__name">{p.nombreProducto}</span>
                <span className="vendido-card__meta">{p.totalVendido} unidades · {p.vecesComprado} compras</span>
              </div>
              <span className="vendido-card__total">${p.ingresoTotal.toFixed(2)}</span>
            </div>
          ))}
        </div>
      </section>

      {/* Comunicación inter-servicios */}
      <section className="section section--highlight">
        <h2 className="section-title">
          🔗 Comunicación entre Microservicios
          <span className="linq-badge">HttpClient → ClienteService</span>
        </h2>
        <p className="section-desc">
          Este endpoint demuestra cómo <strong>PedidoService (puerto 5003)</strong> consulta a <strong>ClienteService (puerto 5002)</strong> por HTTP para obtener la información del cliente y combinarla con sus pedidos.
        </p>
        <div className="interservice-box">
          <div className="interservice-input">
            <label>ID del Cliente:</label>
            <input
              type="number"
              min="1"
              value={selectedClienteId}
              onChange={(e) => setSelectedClienteId(e.target.value)}
              placeholder="Ej: 1"
            />
            <button onClick={handleBuscarCliente} className="btn btn--primary" disabled={loadingCliente}>
              {loadingCliente ? 'Consultando...' : '🔍 Consultar Inter-Servicio'}
            </button>
          </div>
          {clienteInfo && (
            <div className="interservice-result">
              <div className="interservice-msg">{clienteInfo.mensaje}</div>
              {clienteInfo.cliente && (
                <div className="interservice-data">
                  <div className="interservice-cliente">
                    <h4>👤 Datos del Cliente (desde ClienteService:5002)</h4>
                    <div className="cliente-detail">
                      <span><strong>Nombre:</strong> {clienteInfo.cliente.nombre} {clienteInfo.cliente.apellido}</span>
                      <span><strong>Email:</strong> {clienteInfo.cliente.email}</span>
                      <span><strong>Ciudad:</strong> {clienteInfo.cliente.ciudad}</span>
                      <span><strong>Teléfono:</strong> {clienteInfo.cliente.telefono}</span>
                    </div>
                  </div>
                  {clienteInfo.pedidos?.length > 0 && (
                    <div className="interservice-pedidos">
                      <h4>📋 Pedidos del cliente (desde PedidoService:5003)</h4>
                      {clienteInfo.pedidos.map((p) => (
                        <div key={p.id} className="mini-pedido">
                          <span>Pedido #{p.id}</span>
                          <span className={`estado--${p.estado.toLowerCase()}`}>{estadoIcon(p.estado)} {p.estado}</span>
                          <span>${p.total.toFixed(2)}</span>
                          <span>{new Date(p.fecha).toLocaleDateString('es-MX')}</span>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              )}
            </div>
          )}
        </div>
      </section>
    </div>
  );
}
