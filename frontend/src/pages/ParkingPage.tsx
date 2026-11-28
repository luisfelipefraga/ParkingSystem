import { useEffect, useState } from "react";
import { parkingApi } from "../services/api";
import type { ParkingStay } from "../types/ParkingStay";

export default function ParkingPage() {
    const [licensePlate, setLicensePlate] = useState("");
    const [searchPlate, setSearchPlate] = useState("");
    const [parkingStays, setParkingStays] = useState<ParkingStay[]>([]);
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");
    const [searchError, setSearchError] = useState("");
    const [loading, setLoading] = useState(false);

    useEffect(() => {
        parkingApi.getAll()
            .then(setParkingStays)
            .catch((err: Error) => setSearchError(err.message));
    }, []);

    function clearMessages() {
        setMessage("");
        setError("");
        setSearchError("");
    }

    async function loadParkingStays(activeOnly = false) {
        clearMessages();
        setLoading(true);

        try {
            const data = activeOnly
                ? await parkingApi.getActive()
                : await parkingApi.getAll();

            setParkingStays(data);
        } catch (err) {
            setSearchError(
                err instanceof Error
                    ? err.message
                    : "Erro ao consultar veículos."
            );  
        } finally {
            setLoading(false);
        }
    }

    async function registerEntry() {
        clearMessages();

        if (!licensePlate.trim()) {
            setError("Informe a placa do veículo.");
            return;
        }

        setLoading(true);

        try {
            await parkingApi.registerEntry(licensePlate);

            setLicensePlate("");
            setMessage("Entrada registrada com sucesso!");

            const data = await parkingApi.getAll();
            setParkingStays(data);
        } catch (err) {
            setError(
                err instanceof Error ? err.message : "Erro ao registrar entrada."
            );
        } finally {
            setLoading(false);
        }
    }

    async function registerExit() {
        clearMessages();

        if (!licensePlate.trim()) {
            setError("Informe a placa do veículo.");
            return;
        }

        setLoading(true);

        try {
            const result = await parkingApi.registerExit(licensePlate);

            setLicensePlate("");

            setMessage(
                `Saída registrada com sucesso! Valor a pagar: ${
                    formatCurrency(result.totalAmount)
                }`
            );

            const data = await parkingApi.getAll();
            setParkingStays(data);
        } catch (err) {
            setError(
                err instanceof Error ? err.message : "Erro ao registrar saída."
            );
        } finally {
            setLoading(false);
        }
    }

    async function searchByPlate() {
        clearMessages();

        if (!searchPlate.trim()) {
            await loadParkingStays();
            return;
        }

        setLoading(true);

        try {
            const data = await parkingApi.getByPlate(searchPlate);
            setParkingStays(data);
        } catch (err) {
            setParkingStays([]);

            setSearchError(
                err instanceof Error
                    ? err.message
                    : "Erro ao buscar veículo."
            );
        } finally {
            setLoading(false);
        }
    }

    function formatDate(value: string | null) {
        if (!value) return "—";

        return new Date(value).toLocaleString("pt-BR");
    }

    function formatCurrency(value: number | null) {
        if (value === null) return "—";

        return value.toLocaleString("pt-BR", {
            style: "currency",
            currency: "BRL"
        });
    }

    function formatDuration(stay: ParkingStay) {
        if (!stay.exitTime) return "—";

        const entry = new Date(stay.entryTime).getTime();
        const exit = new Date(stay.exitTime).getTime();

        const minutes = Math.max(
            0,
            Math.floor((exit - entry) / 60000)
        );

        const hours = Math.floor(minutes / 60);
        const remainingMinutes = minutes % 60;

        return `${hours}h ${remainingMinutes}min`;
    }

    return (
        <main className="container">
            <h2>Estacionamento</h2>

            <section className="panel">
                <h3>Movimentação de veículos</h3>

                <label htmlFor="licensePlate">
                    Placa do veículo
                </label>

                <div className="actions">
                    <input
                        id="licensePlate"
                        type="text"
                        placeholder="ABC1D23"
                        maxLength={10}
                        value={licensePlate}
                        onChange={(e) =>
                            setLicensePlate(e.target.value.toUpperCase())
                        }
                    />

                    <button
                        className="btn-success"
                        onClick={registerEntry}
                        disabled={loading}
                    >
                        Registrar entrada
                    </button>

                    <button
                        className="btn-primary"
                        onClick={registerExit}
                        disabled={loading}
                    >
                        Registrar saída
                    </button>
                </div>

                {message && (
                    <div className="alert-success">{message}</div>
                )}

                {error && (
                    <div className="alert-error">{error}</div>
                )}
            </section>

            <section className="panel">
                <h3>Histórico de movimentações</h3>

                <div className="actions">
                    <input
                        type="text"
                        aria-label="Buscar pela placa"
                        placeholder="Buscar pela placa"
                        value={searchPlate}
                        maxLength={10}
                        onChange={(e) =>
                            setSearchPlate(e.target.value.toUpperCase())
                        }
                    />

                    <button
                        className="btn-primary"
                        onClick={searchByPlate}
                        disabled={loading}
                    >
                        Buscar
                    </button>

                    <button
                        className="btn-secondary"
                        onClick={() => {
                            setSearchPlate("");
                            void loadParkingStays();
                        }}
                        disabled={loading}
                    >
                        Todos
                    </button>

                    <button
                        className="btn-secondary"
                        onClick={() => {
                            setSearchPlate("");
                            void loadParkingStays(true);
                        }}
                        disabled={loading}
                    >
                        Estacionados
                    </button>
                </div>

                {searchError && (
                    <div className="alert-error" role="alert">
                    {searchError}
                    </div>
                )}        
                <div className="table-container">
                    <table>
                        <thead>
                            <tr>
                                <th>Placa</th>
                                <th>Entrada</th>
                                <th>Saída</th>
                                <th>Duração</th>
                                <th>Valor a pagar</th>
                                <th>Situação</th>
                            </tr>
                        </thead>

                        <tbody>
                            {parkingStays.map((stay) => (
                                <tr key={stay.id}>
                                    <td><strong>{stay.licensePlate}</strong></td>
                                    <td>{formatDate(stay.entryTime)}</td>
                                    <td>{formatDate(stay.exitTime)}</td>
                                    <td>{formatDuration(stay)}</td>
                                    <td>{formatCurrency(stay.totalAmount)}</td>
                                    <td>
                                        <span className={
                                            stay.exitTime
                                                ? "status-finished"
                                                : "status-active"
                                        }>
                                            {stay.exitTime
                                                ? "Finalizado"
                                                : "Estacionado"}
                                        </span>
                                    </td>
                                </tr>
                            ))}

                            {parkingStays.length === 0 && (
                                <tr>
                                    <td colSpan={6} className="empty">
                                        Nenhuma movimentação encontrada.
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </section>
        </main>
    );
}