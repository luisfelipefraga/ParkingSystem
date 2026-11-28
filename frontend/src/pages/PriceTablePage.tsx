import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { priceTableApi } from "../services/api";
import type { PriceTable } from "../types/PriceTable";

export default function PriceTablePage() {
    const [priceTables, setPriceTables] = useState<PriceTable[]>([]);

    const [startDate, setStartDate] = useState("");
    const [endDate, setEndDate] = useState("");
    const [initialHourPrice, setInitialHourPrice] = useState("");
    const [additionalHourPrice, setAdditionalHourPrice] = useState("");

    const [editingId, setEditingId] = useState<number | null>(null);

    const [message, setMessage] = useState("");
    const [error, setError] = useState("");
    const [listError, setListError] = useState("");
    const [loading, setLoading] = useState(false);

    useEffect(() => {
        priceTableApi.getAll()
            .then(setPriceTables)
            .catch((err: Error) => setListError(err.message));
    }, []);

    function resetForm() {
        setStartDate("");
        setEndDate("");
        setInitialHourPrice("");
        setAdditionalHourPrice("");
        setEditingId(null);
    }

    function handleEdit(priceTable: PriceTable) {
        setEditingId(priceTable.id);
        setStartDate(priceTable.startDate);
        setEndDate(priceTable.endDate);
        setInitialHourPrice(String(priceTable.initialHourPrice));
        setAdditionalHourPrice(String(priceTable.additionalHourPrice));

        setMessage("");
        setError("");
    }

    function cancelEdit() {
        resetForm();
        setMessage("");
        setError("");
    }

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        setMessage("");
        setError("");
        setListError("");

        if (!startDate || !endDate ||
            initialHourPrice === "" || additionalHourPrice === "") {
            setError("Preencha todos os campos.");
            return;
        }

        const data = {
            startDate,
            endDate,
            initialHourPrice: Number(initialHourPrice),
            additionalHourPrice: Number(additionalHourPrice)
        };

        setLoading(true);

        try {
            if (editingId !== null) {
                await priceTableApi.update(editingId, data);
                setMessage("Tabela de preços atualizada com sucesso!");
            } else {
                await priceTableApi.create(data);
                setMessage("Tabela de preços cadastrada com sucesso!");
            }

            resetForm();

            try {
                const updatedTables = await priceTableApi.getAll();
                setPriceTables(updatedTables);
            } catch {
                setListError(
                    "Dados salvos, mas não foi possível atualizar a listagem."
                );
            }
        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : "Erro ao salvar tabela de preços."
            );
        } finally {
            setLoading(false);
        }
    }

    function formatDate(value: string) {
        return value.split("-").reverse().join("/");
    }

    function formatCurrency(value: number) {
        return value.toLocaleString("pt-BR", {
            style: "currency",
            currency: "BRL"
        });
    }

    function getStatus(priceTable: PriceTable) {
        const now = new Date();

        const today = [
            now.getFullYear(),
            String(now.getMonth() + 1).padStart(2, "0"),
            String(now.getDate()).padStart(2, "0")
        ].join("-");

        if (today < priceTable.startDate) {
            return "Futura";
        }

        if (today > priceTable.endDate) {
            return "Encerrada";
        }

        return "Vigente";
    }

    return (
        <main className="container">
            <h2>Tabela de preços</h2>

            <section className="panel">
                <h3>
                    {editingId !== null
                        ? "Editar tabela de preços"
                        : "Cadastrar tabela de preços"}
                </h3>

                <form onSubmit={handleSubmit}>
                    <div className="form-grid">
                        <div className="form-field">
                            <label htmlFor="startDate">
                                Início da vigência
                            </label>

                            <input
                                id="startDate"
                                type="date"
                                lang="pt-BR"
                                value={startDate}
                                onChange={(e) =>
                                    setStartDate(e.target.value)
                                }
                                required
                            />
                        </div>

                        <div className="form-field">
                            <label htmlFor="endDate">
                                Fim da vigência
                            </label>

                            <input
                                id="engit dDate"
                                type="date"
                                lang="pt-BR"
                                value={endDate}
                                onChange={(e) =>
                                    setEndDate(e.target.value)
                                }
                                required
                            />
                        </div>

                        <div className="form-field">
                            <label htmlFor="initialHourPrice">
                                Hora inicial (R$)
                            </label>

                            <input
                                id="initialHourPrice"
                                type="number"
                                min="0"
                                step="0.01"
                                placeholder="0,00"
                                value={initialHourPrice}
                                onChange={(e) =>
                                    setInitialHourPrice(e.target.value)
                                }
                                required
                            />
                        </div>

                        <div className="form-field">
                            <label htmlFor="additionalHourPrice">
                                Hora adicional (R$)
                            </label>

                            <input
                                id="additionalHourPrice"
                                type="number"
                                min="0"
                                step="0.01"
                                placeholder="0,00"
                                value={additionalHourPrice}
                                onChange={(e) =>
                                    setAdditionalHourPrice(e.target.value)
                                }
                                required
                            />
                        </div>
                    </div>

                    <div className="actions form-actions">
                        <button
                            type="submit"
                            className="btn-success"
                            disabled={loading}
                        >
                            {loading
                                ? "Salvando..."
                                : editingId !== null
                                    ? "Salvar alterações"
                                    : "Cadastrar tabela"}
                        </button>

                        {editingId !== null && (
                            <button
                                type="button"
                                className="btn-secondary"
                                onClick={cancelEdit}
                                disabled={loading}
                            >
                                Cancelar
                            </button>
                        )}
                    </div>
                </form>

                {message && (
                    <div className="alert-success" role="status">
                        {message}
                    </div>
                )}

                {error && (
                    <div className="alert-error" role="alert">
                        {error}
                    </div>
                )}
            </section>

            <section className="panel">
                <h3>Tabelas cadastradas</h3>

                {listError && (
                    <div className="alert-error" role="alert">
                        {listError}
                    </div>
                )}

                <div className="table-container">
                    <table>
                        <thead>
                            <tr>
                                <th>Início da vigência</th>
                                <th>Fim da vigência</th>
                                <th>Hora inicial</th>
                                <th>Hora adicional</th>
                                <th>Situação</th>
                                <th>Ações</th>
                            </tr>
                        </thead>

                        <tbody>
                            {priceTables.map((priceTable) => {
                                const status = getStatus(priceTable);

                                return (
                                    <tr key={priceTable.id}>
                                        <td>
                                            {formatDate(priceTable.startDate)}
                                        </td>
                                        <td>
                                            {formatDate(priceTable.endDate)}
                                        </td>
                                        <td>
                                            {formatCurrency(
                                                priceTable.initialHourPrice
                                            )}
                                        </td>
                                        <td>
                                            {formatCurrency(
                                                priceTable.additionalHourPrice
                                            )}
                                        </td>
                                        <td>
                                            <span className={
                                                status === "Vigente"
                                                    ? "status-active"
                                                    : status === "Futura"
                                                        ? "status-future"
                                                        : "status-finished"
                                            }>
                                                {status}
                                            </span>
                                        </td>
                                        <td>
                                            <button
                                                type="button"
                                                className="btn-secondary"
                                                onClick={() =>
                                                    handleEdit(priceTable)
                                                }
                                                disabled={loading}
                                            >
                                                Editar
                                            </button>
                                        </td>
                                    </tr>
                                );
                            })}

                            {priceTables.length === 0 && (
                                <tr>
                                    <td colSpan={6} className="empty">
                                        Nenhuma tabela de preços cadastrada.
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