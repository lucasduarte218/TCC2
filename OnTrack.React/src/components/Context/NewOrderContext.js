import React, { createContext, useState, useContext } from 'react';

/* USAR NO DESENVOLVIMENTO */
/* const initialState = {
    order: {
        "description": "",
        companyId: 64,
        customerName: "",
        contractId: 31,
        comments: "",
        payment: {
            "type": "Debit",
            "amount": 0,
            "installments": 1
        },
        company: {
            "companyId": 64,
            "name": "Beer, Schmitt and Ortiz",
            "cnpj": "13.966.961/0001-05",
            "phone": "910.301.7899 x29397",
            "email": "Arne.Crooks@hotmail.com",
            "socialMedia": "http:/ / clinton.net",
            "pixKey": "SM41H801002039171665J3657HW",
            "address": {
                "city": "North Meaghan",
                "complement": "Apt. 202",
                "district": "Buckinghamshire",
                "number": "71568",
                "postalCode": "17866 - 3818",
                "reference": "Accusantium mollitia et dignissimos quaerat.",
                "state": "South Dakota",
                "street": "Estell Village"
            }
        },
        contract: {
            "contractId": 64,
            "status": "Active",
            "name": "Contrato 10/11/2024",
            "company": {
                "companyId": 64,
                "name": "Beer, Schmitt and Ortiz",
                "cnpj": "13.966.961/0001-05"
            },
            "value": 0,
            "totalStandardDeliveries": 10,
            "totalExpressDeliveries": 5,
            "currentStandardDeliveries": 0,
            "currentExpressDeliveries": 0,
            "prices": [{
                "endInMeters": 5000,
                "price": 10
            }, {
                "endInMeters": 10000,
                "price": 20
            }, {
                "endInMeters": 15000,
                "price": 30
            }, {
                "endInMeters": 20000,
                "price": 40
            }, {
                "endInMeters": 25000,
                "price": 50
            }, {
                "endInMeters": 30000,
                "price": 60
            }]
        }
    },
    route: {
        "distanceInMeters": 9383,
        "duration": "00:21:00",
        "encodedPolyline": "rhvU~z_jFBo@rBd@FoBBqBPcFCYL_@Hk@f@_Cj@wBzBiKj@kCjDsObEz@bGvA`LdCb^zHfE`AhIhBzCj@HFbAeEz@gE|D_Q`AeEvBgK`C{Jr@gDC_@bAqEPk@TqAx@qDTMN?PJrCrCLBL?^RlBb@p@HbBPpFt@`@HVEfCh@lBPjAJ`Df@vB^~APBHpDf@hUhCt@Bv@Cp@MTOV[j@iAJ_@b@yBZuAd@aD\\oB|@qGJeAf@gDd@mD\\kBTo@Xc@`@c@f@[~@]|Bo@~CSp@BxEMxGU~ESxCYlDUnESfGOlKa@pEM`J_@nDe@tBKpT{@rOm@|AI`@tI",
        "origin": {
            "city": "Fortaleza",
            "complement": "",
            "district": "Meireles",
            "latitude": -3.7239147,
            "longitude": -38.5068921,
            "number": "200",
            "postalCode": "60115-190",
            "reference": "",
            "state": "Ceará",
            "street": "Rua Monsenhor Bruno"
        },
        "destination": {
            "city": "Fortaleza",
            "complement": "",
            "district": "Edson Queiroz",
            "latitude": -3.7820649,
            "longitude": -38.4828785,
            "number": "",
            "postalCode": "60811-665",
            "reference": "",
            "state": "Ceará",
            "street": "Rua Hermenegildo de Sá Cavalcante"
        },
        cost: 20,
    },
    type: 'Standard'
} */

const initialState = {
    order: {
        description: "",
        companyId: null,
        customerName: "",
        contractId: null,
        comments: "",
        payment: {
            type: "Debit",
            amount: 0.0,
            installments: 1,
            status : "Paid"
        }
    },
    route: null,
    type: 'Standard'
}

const NewOrderContext = createContext();

export const NewOrderProvider = ({ children }) => {
    const [newOrderData, setNewOrderData] = useState(initialState);

    const resetOrderData = () => setNewOrderData(initialState);

    return (
        <NewOrderContext.Provider value={{ newOrderData, setNewOrderData, resetOrderData }}>
            {children}
        </NewOrderContext.Provider>
    );
};

export const useNewOrder = () => useContext(NewOrderContext);
