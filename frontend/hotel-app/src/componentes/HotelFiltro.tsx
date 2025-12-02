import { useState } from "react";
import type { HotelFilters } from "../types/HotelFilters";

interface Props {
  onFilter: (filters: HotelFilters) => void;
}

export function HotelFilter({ onFilter }: Props) {
  const [filters, setFilters] = useState<HotelFilters>({});

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;

    setFilters(prev => ({
      ...prev,
      [name]:
        name.includes("Estrellas") ? Number(value) : value
    }));
  };

  return (
    <div className="filter">
      <input name="nombre" placeholder="Nombre" onChange={handleChange} />
      <input name="ciudad" placeholder="Ciudad" onChange={handleChange} />
      <input name="minEstrellas" type="number" placeholder="Min ★" onChange={handleChange} />
      <input name="maxEstrellas" type="number" placeholder="Max ★" onChange={handleChange} />

      <button onClick={() => onFilter(filters)}>Buscar</button>
    </div>
  );
}
