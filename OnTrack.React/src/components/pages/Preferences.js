import React from 'react';
import { Divider, Persona, Title1, Title3 } from '@fluentui/react-components';
import utils from 'utils/Utils'
import AddressForm from 'components/AddressForm/AddressForm';

export default function Preferences() {

    const account = utils.getUserDataFromCache();

    return (
        <div style={{
            padding: '12px 18px',
            display: 'flex',
            flexDirection: 'column',
            gap: '12px',
            maxWidth: '900px',
            marginLeft: 'auto',
            marginRight: 'auto'
        }}>
            <Title1>Configurações</Title1>

            <Divider>Conta</Divider>
            <Persona name={account.name}
                size='huge'
                presence={{ status: "available" }}
                secondaryText={account.username}
                tertiaryText={account.email}
                quaternaryText={utils.userTypeMap[account.type]} />

            <Divider>Endereço</Divider>

            <AddressForm readOnly value={account.address} />

        </div>
    );
}