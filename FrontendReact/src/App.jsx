import './App.css'
import {BrowserRouter, Route, Routes} from 'react-router-dom'
import MainPage from "./pages/MainPage.jsx";
import PlanesTable from "./pages/PlanesTable.jsx";
import {useEffect, useState} from "react";

function App() {
    const [townData, setTownData] = useState({});
  return (
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<MainPage setTownCoordinates={setTownData} />} />
          <Route path="/planestable" element={<PlanesTable townCoordinates={townData}/>} />
        </Routes>
      </BrowserRouter>
  )
}

export default App
