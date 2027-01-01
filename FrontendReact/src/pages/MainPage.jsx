import TextInput from "../components/TextInput/TextInput.jsx";
import "./MainPage.css";
import {useEffect, useState} from "react";
import {useNavigate} from "react-router-dom";

export default function MainPage({setTownCoordinates}) {
    const [town, setTown] = useState("");
    const [townData, setTownData] = useState([]);
    const [error, setError] = useState("");
    const navigate = useNavigate();
    useEffect(x =>{
        if(town === "") return;
        if(townData.length === 0){
            setError("Nem található a település!");
        }
        else{
            setTownCoordinates(townData[0]);
            navigate("/planestable");
        }
    }, [townData])
    return (
        <div className="mainPage">
            <div className="mainContainer">
                <h1>Flight Fetch <span>v1.0</span></h1>
                <p>Írja be a keresett települést a mezőbe!</p>
                <TextInput name="telepules" label="Település" value={town} setValue={setTown} error={error} />
                <button onClick={FetchTelepules} disabled={town===""}>Keresés</button>
                <p className="info">Használt szolgáltatások: openstreetmap.org, opendata.adsb.fi</p>
            </div>
        </div>
    );
    function FetchTelepules() {
        setError("");
        fetch(`https://nominatim.openstreetmap.org/search?q=${town}&format=json&limit=1`)
            .then(res => res.json())
            .then(data => setTownData(data));
    }
}