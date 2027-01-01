import {useEffect, useRef, useState} from "react";
import "./MainPage.css";


export default function PlanesTable({townCoordinates}){
    const [planes, setPlanes] = useState([]);
    const lastFetched = useRef(null);
    useEffect(x => {
        if(Object.keys(townCoordinates).length === 0)return;
        let key = `${townCoordinates.lat},${townCoordinates.lon}`;
        if(lastFetched.current === key)return;
        lastFetched.current = key;

        fetch(`/adsb/api/v3/lat/${townCoordinates.lat}/lon/${townCoordinates.lon}/dist/25`)
            .then(response =>{
               if(!response.ok)return;
                return response.json()
            } )
            .then(data => setPlanes(data.ac));
    }, [townCoordinates]);
    return(
        <div className="planesPage">
            <div className="planeContainer">
                <p className="highlight">{townCoordinates.name}</p>
                <p className="info">{townCoordinates.display_name}</p>
                <div className="planeTable">
                    <p>Hívójel</p>
                    <p className="right">Szélesség</p>
                    <p>Hosszúság</p>
                    <p className="right">Magasság</p>
                        {planes.map((plane, index) => (
                            <>
                                <p>{plane.flight}</p>
                                <p className="right">{plane.lat}</p>
                                <p>{plane.lon}</p>
                                <p className="right">{plane.alt_baro} m</p>
                            </>
                        ))}
            </div>
            </div>
        </div>
    );
}