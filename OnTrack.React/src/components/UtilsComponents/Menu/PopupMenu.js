import { Menu, MenuList, MenuPopover, MenuTrigger } from "@fluentui/react-components";

export default function PopupMenu({ header, children, ...props }) {
    return (
        <Menu {...props}>
            <MenuTrigger disableButtonEnhancement>
                {header}
            </MenuTrigger>
            <MenuPopover>
                <MenuList>
                    {children}
                </MenuList>
            </MenuPopover>
        </Menu>
    )
}