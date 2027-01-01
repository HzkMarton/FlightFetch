import "./TextInput.css";
import {useState} from "react";

export default function TextInput({name, label, value, setValue, hide = false, autocomplete = "", small=false, disabled=false, error = ""}) {
    const [hidePwd, setHide] = useState(hide);
    let eye = `/sprites.svg#${hidePwd?"eye":"eyehide"}`;
    return(
        <div className={`inputContainer ${small?"small":"medium"}`}>
        <div className={`textContainer ${value?"filled":""} ${error?"errorTxt":""}`}>
            <label htmlFor={name}>{label}</label>
            <input id={name} type={hidePwd?"password":"text"} disabled={disabled} autoComplete={autocomplete} value={value} onChange={(e) => setValue(e.target.value)}/>
            {autocomplete.includes("password")?<svg viewBox="0 0 60 60" onMouseDown={e => e.preventDefault()} onClick={e => setHide(!hidePwd)}><use href={eye}></use></svg>:""}
        </div>
            <p className={`error ${error?"show":""}`}>{error}</p>
        </div>
    );
}