import { useState } from "react";
import Header from "./components/Header";
import ParkingPage from "./pages/ParkingPage";
import PriceTablePage from "./pages/PriceTablePage";
import "./styles/global.css";

export default function App() {
    const [activePage, setActivePage] = useState<"parking" | "prices">(
        "parking"
    );

    return (
        <>
            <Header
                activePage={activePage}
                onPageChange={setActivePage}
            />

            {activePage === "parking" ? (
                <ParkingPage />
            ) : (
                <PriceTablePage />
            )}
        </>
    );
}