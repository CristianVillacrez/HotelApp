import type { Hotel } from "../api/hotelApi";

export function HotelCard({ hotel }: { hotel: Hotel }) {
  return (
    <div className="hotel-card">
      <h3>{hotel.nombre}</h3>
      <p>{hotel.ciudad}</p>
      <p>{hotel.direccion}</p>
      <strong>{"★".repeat(hotel.estrellas)}</strong>
    </div>
  );
}
