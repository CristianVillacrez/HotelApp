import { useEffect, useState } from "react";
import { getHoteles } from "../api/hotelApi";
import type { Hotel } from "../api/hotelApi";
import type { HotelFilters } from "../types/HotelFilters";

export const useHotels = () => {
  const [hotels, setHotels] = useState<Hotel[]>([]);
  const [loading, setLoading] = useState(false);

  const fetchHotels = async (filters?: HotelFilters) => {
    setLoading(true);
    const data = await getHoteles(filters);
    setHotels(data);
    setLoading(false);
  };

  useEffect(() => {
    const loadHotels = async () => {
      await fetchHotels();
    };

    loadHotels();
  }, []);

  return { hotels, loading, fetchHotels };
};
