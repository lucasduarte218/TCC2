import { React } from 'react';
import utils from 'utils/Utils';
import {
    Button,
    Divider,
    Field,
    Input,
    Persona
} from '@fluentui/react-components';
import 'styles/ProfilePage.css'

export default function ProfilePage() {

    const userData = utils.getUserDataFromCache();

    return (
        <>
            <div className='profile-page-root'>
                <h2>Perfil</h2>
                <Persona name={userData.name}
                    primaryText={userData.name}
                    color='brand'
                    activeAppearance='shadow'
                    imageUrl='https://via.placeholder.com/150'
                    secondaryText={userData.username}
                    tertiaryText={userData.email}
                    quaternaryText={userData.phone}
                    textAlignment='center'
                    size='huge'
                />

                <Divider>Atualizar dados</Divider>
                <div className='person-data-container'>
                    <Field label='Nome'>
                        <Input value={userData.name} disabled />
                    </Field>

                    <Field label='Usuário'>
                        <Input value={userData.username} disabled />
                    </Field>

                    <Field label='Senha'>
                        <Input type='password' value='11111' disabled />
                    </Field>

                    <Field label='Repetir senha'>
                        <Input type='password' value='11111' disabled />
                    </Field>
                </div>
                <Button disabled type='submit' appearance='primary'>Salvar</Button>
            </div>
        </>
    )
}