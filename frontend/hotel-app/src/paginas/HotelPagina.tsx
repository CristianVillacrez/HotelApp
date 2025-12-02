import { HotelFilter } from "../componentes/HotelFiltro";
import { HotelCard } from "../componentes/HotelCard";
import { useHotels } from "../hooks/useHoteles";
import "../styles/grid.css";

export function HotelListPage() {
  const { hotels, loading, fetchHotels } = useHotels();

  return (
    <>
      <HotelFilter onFilter={fetchHotels} />

      {loading && <p>Cargando...</p>}

      <div className="hotel-grid">
        {hotels.map(h => (
          <HotelCard key={h.id} hotel={h} />
        ))}
      </div>
    </>
  );
}
