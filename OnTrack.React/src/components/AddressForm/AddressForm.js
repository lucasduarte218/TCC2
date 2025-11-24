import React from 'react'
import { Combobox, Field, Input, Option, Select } from "@fluentui/react-components";
import TextBox from "../UtilsComponents/TextBox";
import { useState } from 'react';
import './AddressForm.css'

export default React.forwardRef(function AddressForm(props, ref) {
    const states = [
        "Acre",
        "Alagoas",
        "Amapá",
        "Amazonas",
        "Bahia",
        "Ceará",
        "Distrito Federal",
        "Espírito Santo",
        "Goiás",
        "Maranhão",
        "Mato Grosso",
        "Mato Grosso do Sul",
        "Minas Gerais",
        "Pará",
        "Paraíba",
        "Paraná",
        "Pernambuco",
        "Piauí",
        "Rio de Janeiro",
        "Rio Grande do Norte",
        "Rio Grande do Sul",
        "Rondônia",
        "Roraima",
        "Santa Catarina",
        "São Paulo",
        "Sergipe",
        "Tocantins"
    ];

    const [address, setAddress] = useState(props.value ?? {
        street: "",
        number: "",
        complement: "",
        district: "",
        postalCode: "",
        city: "",
        state: "",
        reference: ""
    })



    const onChange = (e, property) => {
        const newAddress = {
            ...address,
            [property]: e.target.value
        };
        setAddress(newAddress);
        if (props.onChange != null) {
            props.onChange(newAddress);
        }
    };

    return (
        <div>
            <div className="address-form-root-container">
                <TextBox size={props.size} readOnly={props.readOnly} label='Rua' onChange={(e) => onChange(e, 'street')} value={address.street} />
                <TextBox size={props.size} readOnly={props.readOnly} label='Número' onChange={(e) => onChange(e, 'number')} value={address.number} />
                <TextBox size={props.size} readOnly={props.readOnly} label='Complemento' onChange={(e) => onChange(e, 'complement')} value={address.complement} />
                <TextBox size={props.size} readOnly={props.readOnly} label='Referência' onChange={(e) => onChange(e, 'reference')} value={address.reference} />
                <TextBox size={props.size} readOnly={props.readOnly} label='CEP' onChange={(e) => onChange(e, 'postalCode')} value={address.postalCode} />
                <TextBox size={props.size} readOnly={props.readOnly} label='Bairro' onChange={(e) => onChange(e, 'district')} value={address.district} />
                <TextBox size={props.size} readOnly={props.readOnly} label='Cidade' onChange={(e) => onChange(e, 'city')} value={address.city} />
                <Field size={props.size} label='Estado'>
                    {props.readOnly
                        ? <Input readOnly value={address.state} />
                        : <Select
                            defaultValue={address.state}
                            autoComplete='off'
                            onChange={(e, o) => {
                                e.target.value = o.value;
                                onChange(e, 'state')
                            }}>
                            <option value={''}>Nenhuma seleção</option>
                            {states.map(s => <option value={s} key={s}>{s}</option>)}
                        </Select>
                    }
                </Field>
            </div>
        </div>
    )
});
