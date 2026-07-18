import { useState, useEffect } from 'react';
import DataTable from '../components/DataTable';
import { fetchClientes, fetchClientesEstadisticas } from '../services/api';

export default function Clientes() {
  const [clientes, setClientes] = useState([]);
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function loadData() {
      try {
        const [clientesData, statsData] = await Promise.all([
          fetchClientes(),
          fetchClientesEstadisticas()
        ]);
        setClientes(clientesData);
        setStats(statsData);
      } catch (err) {
        console.error('Error cargando clientes:', err);
      } finally {
        setLoading(false);
      }
    }
    loadData();
  }, []);

  const columns = [
    { header: 'ID', accessor: 'id' },
    { header: 'Nombre', render: (r) => <strong>{r.nombre} {r.apellido}</strong> },
    { header: 'Email', render: (r) => <span className="email">{r.email}</span> },
    { header: 'Teléfono', accessor: 'telefono' },
    { header: 'Ciudad', render: (r) => <span className="badge">{r.ciudad}</span> },
    { header: 'Registro', render: (r) => new Date(r.fechaRegistro).toLocaleDateString('es-MX') },
    { header: 'Estado', render: (r) => r.activo ? <span className="tag tag--active">Activo</span> : <span className="tag tag--inactive">Inactivo</span> },
  ];

  if (loading) return <div className="page-loader"><div className="spinner" /><p>Cargando clientes...</p></div>;

  return (
    <div className="page clientes-page">
      <div className="page-header">
        <h1>👤 Clientes</h1>
        <p className="page-subtitle">Gestión y estadísticas de clientes</p>
      </div>

      {/* Tabla de clientes */}
      <section className="section">
        <h2 className="section-title">
          Listado de Clientes
          <span className="count-badge">{clientes.length} clientes</span>
          <span className="linq-badge">LINQ Where + OrderBy</span>
        </h2>
        <DataTable columns={columns} data={clientes} emptyMessage="No hay clientes registrados" />
      </section>

      {/* Estadísticas por ciudad */}
      {stats?.clientesPorCiudad && (
        <section className="section">
          <h2 className="section-title">
            Clientes por Ciudad
            <span className="linq-badge">LINQ GroupBy + Count</span>
          </h2>
          <div className="city-grid">
            {stats.clientesPorCiudad.map((c, i) => (
              <div key={i} className="city-card">
                <div className="city-card__header">
                  <span className="city-card__icon">🏙️</span>
                  <span className="city-card__name">{c.ciudad}</span>
                </div>
                <span className="city-card__count">{c.cantidadClientes} cliente{c.cantidadClientes !== 1 ? 's' : ''}</span>
                <ul className="city-card__list">
                  {c.clientes.map((name, j) => (
                    <li key={j}>{name}</li>
                  ))}
                </ul>
              </div>
            ))}
          </div>
        </section>
      )}
    </div>
  );
}
