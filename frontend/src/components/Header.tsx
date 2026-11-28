interface HeaderProps {
    activePage: "parking" | "prices";
    onPageChange: (page: "parking" | "prices") => void;
}

export default function Header({
    activePage,
    onPageChange
}: HeaderProps) {
    return (
        <header className="header">
            <div className="header-content">
                <h1>ParkingSystem</h1>
                <p>Controle de estacionamento</p>

                <nav>
                    <button
                        className={activePage === "parking" ? "active" : ""}
                        onClick={() => onPageChange("parking")}
                    >
                        Estacionamento
                    </button>

                    <button
                        className={activePage === "prices" ? "active" : ""}
                        onClick={() => onPageChange("prices")}
                    >
                        Tabela de preços
                    </button>
                </nav>
            </div>
        </header>
    );
}