import axios from "axios";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL
});

export interface Hotel {
  id: number;
  nombre: string;
  direccion: string;
  ciudad: string;
  estrellas: number;
}

export const getHoteles = async (filtros?: {
  nombre?: string;
  ciudad?: string;
  minEstrellas?: number|"";
  maxEstrellas?: number|"";
}) => {

const filtrosLimpio = Object.fromEntries(
    Object.entries(filtros ?? {}).filter(
      ([, value]) =>
        value !== undefined &&
        value !== null &&
        value !== "" &&
        value !== 0
    )
  );

  const response = await api.get<Hotel[]>("/hoteles", {
    params: filtrosLimpio
  });

  return response.data;

};
