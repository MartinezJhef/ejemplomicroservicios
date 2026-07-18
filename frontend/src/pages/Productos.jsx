import { useState, useEffect } from 'react';
import DataTable from '../components/DataTable';
import { fetchProductos, fetchProductosEstadisticas, fetchBuscarProductos, fetchProductosTop } from '../services/api';

export default function Productos() {
  const [productos, setProductos] = useState([]);
  const [stats, setStats] = useState(null);
  const [topProductos, setTopProductos] = useState([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [filterCat, setFilterCat] = useState('Todas');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function loadData() {
      try {
        const [prodData, statsData, topData] = await Promise.all([
          fetchProductos(),
          fetchProductosEstadisticas(),
          fetchProductosTop(5)
        ]);
        setProductos(prodData);
        setStats(statsData);
        setTopProductos(topData.productos || []);
      } catch (err) {
        console.error('Error cargando productos:', err);
      } finally {
        setLoading(false);
      }
    }
    loadData();
  }, []);

  const handleSearch = async () => {
    if (!searchTerm.trim()) {
      const data = await fetchProductos();
      setProductos(data);
      return;
    }
    const data = await fetchBuscarProductos(searchTerm);
    setProductos(data.productos || []);
  };

  const categorias = ['Todas', ...new Set(productos.map(p => p.categoria))];

  const filtered = filterCat === 'Todas'
    ? productos
    : productos.filter(p => p.categoria === filterCat);

  const columns = [
    { header: 'ID', accessor: 'id' },
    { header: 'Nombre', accessor: 'nombre', render: (row) => <strong>{row.nombre}</strong> },
    { header: 'Categoría', render: (row) => <span className="badge">{row.categoria}</span> },
    { header: 'Precio', render: (row) => <span className="price">${row.precio.toFixed(2)}</span> },
    { header: 'Stock', render: (row) => (
      <span className={`stock ${row.stock === 0 ? 'stock--out' : row.stock < 50 ? 'stock--low' : 'stock--ok'}`}>
        {row.stock}
      </span>
    )},
    { header: 'Estado', render: (row) => row.activo ? <span className="tag tag--active">Activo</span> : <span className="tag tag--inactive">Inactivo</span> },
  ];

  if (loading) return <div className="page-loader"><div className="spinner" /><p>Cargando productos...</p></div>;

  return (
    <div className="page productos-page">
      <div className="page-header">
        <h1>📦 Productos</h1>
        <p className="page-subtitle">Gestión del catálogo de productos</p>
      </div>

      {/* Search & Filters */}
      <section className="section">
        <div className="toolbar">
          <div className="search-box">
            <input
              type="text"
              placeholder="Buscar producto..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
            />
            <button onClick={handleSearch} className="btn btn--primary">🔍 Buscar</button>
          </div>
          <div className="filter-chips">
            {categorias.map((cat) => (
              <button
                key={cat}
                className={`chip ${filterCat === cat ? 'chip--active' : ''}`}
                onClick={() => setFilterCat(cat)}
              >
                {cat}
              </button>
            ))}
          </div>
        </div>
      </section>

      {/* Table */}
      <section className="section">
        <h2 className="section-title">
          Listado de Productos
          <span className="count-badge">{filtered.length} resultados</span>
          <span className="linq-badge">LINQ Where + OrderBy</span>
        </h2>
        <DataTable columns={columns} data={filtered} emptyMessage="No se encontraron productos" />
      </section>

      {/* Top caros */}
      <section className="section">
        <h2 className="section-title">
          Top 5 Más Caros
          <span className="linq-badge">LINQ OrderByDescending + Take</span>
        </h2>
        <div className="top-grid">
          {topProductos.map((p, i) => (
            <div key={p.id} className="top-card">
              <span className="top-card__rank">#{i + 1}</span>
              <div className="top-card__info">
                <span className="top-card__name">{p.nombre}</span>
                <span className="top-card__cat">{p.categoria}</span>
              </div>
              <span className="top-card__price">${p.precio.toFixed(2)}</span>
            </div>
          ))}
        </div>
      </section>

      {/* Estadísticas */}
      {stats?.porCategoria && (
        <section className="section">
          <h2 className="section-title">
            Estadísticas por Categoría
            <span className="linq-badge">LINQ GroupBy + Sum + Average</span>
          </h2>
          <DataTable
            columns={[
              { header: 'Categoría', accessor: 'categoria', render: (r) => <strong>{r.categoria}</strong> },
              { header: 'Productos', accessor: 'cantidadProductos' },
              { header: 'Precio Prom.', render: (r) => `$${r.precioPromedio}` },
              { header: 'Precio Mín.', render: (r) => `$${r.precioMinimo}` },
              { header: 'Precio Máx.', render: (r) => `$${r.precioMaximo}` },
              { header: 'Stock Total', accessor: 'stockTotal' },
              { header: 'Valor Inventario', render: (r) => <strong>${r.valorInventario.toLocaleString()}</strong> },
            ]}
            data={stats.porCategoria}
          />
        </section>
      )}
    </div>
  );
}
