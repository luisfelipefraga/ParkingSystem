export interface PriceTable {
    id: number;
    startDate: string;
    endDate: string;
    initialHourPrice: number;
    additionalHourPrice: number;
}

export interface PriceTableRequest {
    startDate: string;
    endDate: string;
    initialHourPrice: number;
    additionalHourPrice: number;
}