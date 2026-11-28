export interface ParkingStay {
    id: number;
    licensePlate: string;
    entryTime: string;
    exitTime: string | null;
    totalAmount: number | null;
    initialPriceApplied: number;
    additionalPriceApplied: number;
}