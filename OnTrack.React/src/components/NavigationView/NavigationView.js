import NavigationViewItem from "./NavigationViewItem";
import { Drawer, DrawerBody, DrawerFooter, DrawerHeader } from "@fluentui/react-components";
import 'styles/NavigationView.css'
export default function NavigationView(props) {
    return (

        <Drawer
            {...props}
        >
            {props.header &&
                <DrawerHeader style={{
                    padding: 0,
                    justifyContent: 'center',
                    background: 'var(--colorNeutralBackground2)'
                }}>
                    {props.header}
                </DrawerHeader>
            }
            <DrawerBody style={{
                padding: 0,
                background: 'var(--colorNeutralBackground2)'
            }}>
                <ul className="navigation-view">
                    {props.items?.map(x =>
                        <NavigationViewItem
                            key={x.key}
                            selected={props.selected === x.key}
                            name={x.name}
                            link={x.link}
                            icon={props.selected === x.key ? x.selectedIcon : x.regularIcon}
                        />)}
                </ul>
            </DrawerBody>
            {props.footerItems &&
                <DrawerFooter style={{
                    padding: 0,
                    justifyContent: 'center',
                    background: 'var(--colorNeutralBackground2)'
                }}>
                    <ul className="navigation-view">
                        {props.footerItems.map(x =>
                            <NavigationViewItem
                                key={x.key}
                                selected={props.selected === x.key}
                                name={x.name}
                                link={x.link}
                                icon={props.selected === x.key ? x.selectedIcon : x.regularIcon}
                            />)}
                    </ul>
                </DrawerFooter>
            }
        </Drawer>
    )
}