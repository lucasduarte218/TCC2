import { useState } from 'react';
import { useNavigate } from "react-router-dom";

import {
    Menu,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger,
    MenuDivider,
    MenuItemRadio,
    Avatar,
    Button,
} from '@fluentui/react-components'

import utils from 'utils/Utils'
import './AppHeader.css'

export default function AppHeader({ showMenu, userData, children, onThemeChanged }) {
    let savedTheme = utils.getData("theme", localStorage)
    if (!savedTheme)
        savedTheme = "default";
    const [selectedTheme, setSelectedTheme] = useState({ theme: [savedTheme] });
    const onChanged = (_, { name, checkedItems }) => {
        setSelectedTheme({ [name]: checkedItems });
        utils.saveData("theme", checkedItems.find(x => x === "default") ? null : checkedItems[0], localStorage);
        onThemeChanged?.(utils.getData("theme", localStorage));
    }

    const navigate = useNavigate();

    return (

        <div className="app-header">
            <div>
                {children}
            </div>
            {showMenu && <div
                style={{
                    height: 'calc(var(--app-header-height) - 4px)',
                    padding: '2px 6px',
                    display: 'grid',
                    alignItems: 'center'
                }}>
                <Menu>
                    <MenuTrigger disableButtonEnhancement>
                        <Button
                            appearance='transparent'
                            style={{ height: '34px', minWidth: '32px' }}
                            disabled={!userData}>
                            <Avatar
                                name={userData?.name}
                            />
                        </Button>
                    </MenuTrigger>

                    <MenuPopover>
                        <MenuList>
                            <MenuItem onClick={_ => navigate('/orders')} >Início</MenuItem>
                            <MenuItem onClick={_ => navigate('/preferences#profile', userData)} >Perfil</MenuItem>
                            <MenuDivider />
                            <AppearanceSubMenu selectedTheme={selectedTheme} onChanged={onChanged} />
                            <MenuDivider />
                            <MenuItem onClick={_ => navigate('/preferences')} >Configurações</MenuItem>
                            <MenuDivider />
                            <MenuItem onClick={_ => navigate('/logout')} href="/logout">Sair</MenuItem>
                        </MenuList>
                    </MenuPopover>
                </Menu>
            </div>}
        </div >
    )
}

function AppearanceSubMenu({ selectedTheme, onChanged }) {
    return (
        <Menu checkedValues={selectedTheme}
            onCheckedValueChange={onChanged}>
            <MenuTrigger disableButtonEnhancement>
                <MenuItem>Tema</MenuItem>
            </MenuTrigger>

            <MenuPopover>
                <MenuList>
                    <MenuItemRadio name="theme" value='default'>Padrão</MenuItemRadio>
                    <MenuItemRadio name="theme" value='light'>Claro</MenuItemRadio>
                    <MenuItemRadio name="theme" value='dark'>Escuro</MenuItemRadio>
                </MenuList>
            </MenuPopover>
        </Menu>
    )
}