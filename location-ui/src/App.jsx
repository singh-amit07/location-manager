import "./App.css";
import api from "./services/api";
import { useEffect, useState } from "react";

import {
    FaEdit,
    FaTrash,
    FaBars
}
    from "react-icons/fa";

function App() {

    const [countries, setCountries] = useState([]);

    const [states, setStates] = useState([]);

    const [districts, setDistricts] = useState([]);

    const [countryId, setCountryId] = useState("");

    const [stateId, setStateId] = useState("");

    const [districtName, setDistrictName] = useState("");

    const [data, setData] = useState([]);

    const [editId, setEditId] = useState(null);



    const loadLocations =
        async () => {

            const res =
                await api.get(
                    "/district"
                );

            setData(
                res.data
            );

        };



    const loadStates =
        async (id) => {

            setCountryId(
                id
            );

            setStateId("");

            setDistricts([]);

            const res =
                await api.get(
                    `/state/country/${id}`
                );

            setStates(
                res.data
            );

        };



    const loadDistrict =
        async (id) => {

            setStateId(
                id
            );

            const res =
                await api.get(
                    `/district/state/${id}`
                );

            setDistricts(
                res.data
            );

        };



    const addLocation =
        async () => {

            if (
                !countryId ||
                !stateId ||
                !districtName
            ) {
                alert(
                    "Fill all fields"
                );

                return;
            }

            try {

                if (
                    editId
                ) {

                    await api.put(

                        `/district/${editId}`,

                        {
                            districtName,
                            stateId
                        }

                    );

                    alert(
                        "Updated"
                    );

                    setEditId(
                        null
                    );

                }

                else {

                    await api.post(

                        "/district",

                        {
                            districtName,
                            stateId
                        }

                    );

                    alert(
                        "Added"
                    );

                }

                loadLocations();

                setDistrictName("");

            }
            catch {

                alert(
                    "Error"
                );

            }

        };



    const deleteLocation =
        async (id) => {

            if (
                !window.confirm(
                    "Delete Location?"
                )
            )
                return;

            await api.delete(
                `/district/${id}`
            );

            loadLocations();

        };



    const editLocation =
        async (item) => {

            setEditId(
                item.districtId
            );

            setCountryId(
                item.countryId
            );

            await loadStates(
                item.countryId
            );

            setStateId(
                item.stateId
            );

            setDistrictName(
                item.districtName
            );

        };


    useEffect(
        () => {

            loadLocations();

            api
                .get(
                    "/country"
                )

                .then(
                    res =>

                        setCountries(
                            res.data
                        )

                );

        },
        []
    );



    return (

        <div className="layout">

            <div className="sidebar">

                <h2>
                    🌍 Location Manager
                </h2>

                <ul>

                    <li className="active">
                        Dashboard
                    </li>

                    <li>
                        Country
                    </li>

                    <li>
                        State
                    </li>

                    <li>
                        District
                    </li>

                </ul>

            </div>



            <div className="main">

                <div className="top">

                    <div>

                        <FaBars />

                        <h1>
                            Dashboard
                        </h1>

                        <p>
                            Manage Countries,
                            States and Districts
                        </p>

                    </div>

                    <div className="user">
                        A
                    </div>

                </div>



                <div className="content">

                    <div className="left">

                        <div className="card">

                            <h2>
                                Add New Location
                            </h2>



                            <select

                                value={
                                    countryId
                                }

                                onChange={
                                    e =>

                                        loadStates(
                                            e.target.value
                                        )

                                }

                            >

                                <option value="">
                                    Select Country
                                </option>

                                {

                                    countries.map(

                                        x =>

                                            <option
                                                key={
                                                    x.countryId
                                                }

                                                value={
                                                    x.countryId
                                                }
                                            >

                                                {x.countryName}

                                            </option>

                                    )

                                }

                            </select>



                            <select

                                value={
                                    stateId
                                }

                                onChange={
                                    e =>

                                        loadDistrict(
                                            e.target.value
                                        )

                                }

                            >

                                <option value="">
                                    Select State
                                </option>

                                {

                                    states.map(

                                        x =>

                                            <option

                                                key={
                                                    x.stateId
                                                }

                                                value={
                                                    x.stateId
                                                }

                                            >

                                                {x.stateName}

                                            </option>

                                    )

                                }

                            </select>



                            <input

                                type="text"

                                placeholder=
                                "Enter District"

                                value={
                                    districtName
                                }

                                onChange={
                                    e =>

                                        setDistrictName(
                                            e.target.value
                                        )

                                }

                            />



                            <button
                                onClick={addLocation}
                            >

                                {

                                    editId

                                        ?

                                        "Update Location"

                                        :

                                        "Add Location"

                                }

                            </button>

                        </div>

                    </div>



                    <div className="tableCard">

                        <h2>
                            Location List
                        </h2>

                        <table>

                            <thead>

                                <tr>

                                    <th>
                                        Country
                                    </th>

                                    <th>
                                        State
                                    </th>

                                    <th>
                                        District
                                    </th>

                                    <th>
                                        Action
                                    </th>

                                </tr>

                            </thead>



                            <tbody>

                                {

                                    data.map(

                                        x =>

                                            <tr

                                                key={
                                                    x.districtId
                                                }

                                            >

                                                <td>
                                                    {x.countryName}
                                                </td>

                                                <td>
                                                    {x.stateName}
                                                </td>

                                                <td>
                                                    {x.districtName}
                                                </td>

                                                <td>

                                                    <button

                                                        onClick={
                                                            () =>

                                                                editLocation(
                                                                    x
                                                                )

                                                        }

                                                    >

                                                        <FaEdit />

                                                    </button>



                                                    <button

                                                        onClick={
                                                            () =>

                                                                deleteLocation(
                                                                    x.districtId
                                                                )

                                                        }

                                                    >

                                                        <FaTrash />

                                                    </button>

                                                </td>

                                            </tr>

                                    )

                                }

                            </tbody>

                        </table>

                    </div>

                </div>

            </div>

        </div>

    );

}



export default App;