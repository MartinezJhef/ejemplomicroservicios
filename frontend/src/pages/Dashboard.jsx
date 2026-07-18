import { useState, useEffect } from 'react';
import StatCard from '../components/StatCard';
import { fetchSalud, fetchProductosEstadisticas, fetchClientesEstadisticas, fetchPedidosEstadisticas } from '../services/api';

export default function Dashboard() {
  const [salud, setSalud] = useState(null);
  const [prodStats, setProdStats] = useState(null);
  const [clienteStats, setClienteStats] = useState(null);
  const [pedidoStats, setPedidoStats] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function loadData() {
      try {
        const [saludData, prodData, clienteData, pedidoData] = await Promise.all([
          fetchSalud(),
          fetchProductosEstadisticas(),
          fetchClientesEstadisticas(),
          fetchPedidosEstadisticas()
        ]);
        setSalud(saludData);
        setProdStats(prodData);
        setClienteStats(clienteData);
        setPedidoStats(pedidoData);
      } catch (err) {
        console.error('Error cargando dashboard:', err);
      } finally {
        setLoading(false);
      }
    }
    loadData();
  }, []);

  if (loading) return <div className="page-loader"><div className="spinner" /><p>Cargando dashboard...</p></div>;

  return (
    <div className="page dashboard-page">
      <div className="page-header">
        <h1>📊 Dashboard General</h1>
        <p className="page-subtitle">Estado en tiempo real de los microservicios</p>
      </div>

      {/* Health Check */}
      <section className="section">
        <h2 className="section-title">Estado de los Microservicios</h2>
        <div className="health-grid">
          {salud?.microservicios?.map((s, i) => (
            <div key={i} className={`health-card ${s.estado?.includes('✅') ? 'health-card--ok' : 'health-card--down'}`}>
              <div className="health-card__status">{s.estado?.includes('✅') ? '🟢' : '🔴'}</div>
              <div className="health-card__info">
                <span className="health-card__name">{s.nombre}</span>
                <span className="health-card__port">Puerto {s.puerto}</span>
              </div>
              <div className="health-card__badge">
                {s.estado?.includes('✅') ? 'Activo' : 'Inactivo'}
              </div>
            </div>
          ))}
        </div>
      </section>

      {/* Stats Cards */}
      <section className="section">
        <h2 className="section-title">Resumen General</h2>
        <div className="stats-grid">
          <StatCard
            icon="📦"
            title="Productos"
            value={prodStats?.totalProductos ?? '—'}
            subtitle={`${prodStats?.totalCategorias ?? 0} categorías`}
            color="purple"
          />
          <StatCard
            icon="👤"
            title="Clientes Activos"
            value={clienteStats?.totalClientesActivos ?? '—'}
            subtitle={`${clienteStats?.totalCiudades ?? 0} ciudades`}
            color="blue"
          />
          <StatCard
            icon="🛒"
            title="Pedidos Activos"
            value={pedidoStats?.pedidosActivos ?? '—'}
            subtitle={`${pedidoStats?.clientesUnicos ?? 0} clientes únicos`}
            color="green"
          />
          <StatCard
            icon="💰"
            title="Valor Inventario"
            value={`$${(prodStats?.valorTotalInventario ?? 0).toLocaleString()}`}
            subtitle="Total en stock"
            color="gold"
          />
          <StatCard
            icon="📈"
            title="Ingresos Totales"
            value={`$${(pedidoStats?.ingresoTotal ?? 0).toLocaleString()}`}
            subtitle={`Promedio: $${pedidoStats?.promedioVenta ?? 0}`}
            color="cyan"
          />
          <StatCard
            icon="🏆"
            title="Venta Mayor"
            value={`$${(pedidoStats?.ventaMayor ?? 0).toLocaleString()}`}
            subtitle={`Total productos vendidos: ${pedidoStats?.totalProductosVendidos ?? 0}`}
            color="orange"
          />
        </div>
      </section>

      {/* Categorías */}
      {prodStats?.porCategoria && (
        <section className="section">
          <h2 className="section-title">Inventario por Categoría <span className="linq-badge">LINQ GroupBy</span></h2>
          <div className="category-grid">
            {prodStats.porCategoria.map((cat, i) => (
              <div key={i} className="category-card">
                <div className="category-card__header">
                  <span className="category-card__name">{cat.categoria}</span>
                  <span className="category-card__count">{cat.cantidadProductos} productos</span>
                </div>
                <div className="category-card__bar">
                  <div
                    className="category-card__fill"
                    style={{ width: `${Math.min((cat.valorInventario / prodStats.valorTotalInventario) * 100, 100)}%` }}
                  />
                </div>
                <div className="category-card__details">
                  <span>Stock: {cat.stockTotal}</span>
                  <span>Valor: ${cat.valorInventario.toLocaleString()}</span>
                </div>
              </div>
            ))}
          </div>
        </section>
      )}

      {/* Estado pedidos */}
      {pedidoStats?.porEstado && (
        <section className="section">
          <h2 className="section-title">Pedidos por Estado</h2>
          <div className="status-grid">
            {pedidoStats.porEstado.map((estado, i) => (
              <div key={i} className="status-card">
                <span className="status-card__icon">
                  {estado.estado === 'Entregado' ? '✅' : estado.estado === 'Enviado' ? '📦' : estado.estado === 'Cancelado' ? '❌' : '⏳'}
                </span>
                <span className="status-card__estado">{estado.estado}</span>
                <span className="status-card__count">{estado.cantidad}</span>
                <span className="status-card__monto">${estado.montoTotal.toLocaleString()}</span>
              </div>
            ))}
          </div>
        </section>
      )}
    </div>
  );
}
