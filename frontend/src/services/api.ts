import type { ParkingStay } from "../types/ParkingStay";
import type {
    PriceTable,
    PriceTableRequest
} from "../types/PriceTable";

const API_URL = "http://localhost:5000/api";

async function request<T>(
    endpoint: string,
    options?: RequestInit
): Promise<T> {
    const response = await fetch(`${API_URL}${endpoint}`, {
        ...options,
        headers: {
            "Content-Type": "application/json",
            ...options?.headers
        }
    });

    if (!response.ok) {
        const error = await response.json().catch(() => null);

        throw new Error(
            error?.message ||
            error?.title ||
            "Não foi possível realizar a operação."
        );
    }

    return response.json() as Promise<T>;
}

export const parkingApi = {
    getAll: () =>
        request<ParkingStay[]>("/parking"),

    getActive: () =>
        request<ParkingStay[]>("/parking/active"),

    getByPlate: (plate: string) =>
        request<ParkingStay[]>(
            `/parking/plate/${encodeURIComponent(plate)}`
        ),

    registerEntry: (licensePlate: string) =>
        request<ParkingStay>("/parking/entry", {
            method: "POST",
            body: JSON.stringify({ licensePlate })
        }),

    registerExit: (licensePlate: string) =>
        request<ParkingStay>("/parking/exit", {
            method: "POST",
            body: JSON.stringify({ licensePlate })
        })
};

export const priceTableApi = {
    getAll: () =>
        request<PriceTable[]>("/prices"),

    create: (data: PriceTableRequest) =>
        request<PriceTable>("/prices", {
            method: "POST",
            body: JSON.stringify(data)
        }),

    update: (id: number, data: PriceTableRequest) =>
        request<PriceTable>(`/prices/${id}`, {
            method: "PUT",
            body: JSON.stringify(data)
        })
};