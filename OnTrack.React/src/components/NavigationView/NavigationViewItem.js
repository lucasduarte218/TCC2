import { useNavigate } from 'react-router-dom';
import './NavigationViewItem.css'

export default function NavigationViewItem(props) {
    const navigate = useNavigate();
    return <>
        <li style={{
            color: `var(${props.selected ? '--vai-vuado-color' : '--colorNeutralForeground1'})`,
            fontWeight: `${props.selected ? '700' : '400'}`,
            padding: `${props.selected ? '10px 10px 10px 6px' : '10px'}`,
            borderLeft: `${props.selected ? '4px solid var(--vai-vuado-color)' : 'none'}`
        }}
        >
            <a className='navigation-view-link' href={props.link} onClick={(e) => {
                e.preventDefault();
                if (e.ctrlKey) {
                    window.open(props.link, '_blank', 'rel=noopener noreferrer')
                } else {
                    navigate(props.link)
                }
            }}>
                <span className='navigation-view-link'>
                    {props.icon}
                    <span style={{
                        maxWidth: '100%',
                        overflowWrap: 'break-word',
                        fontSize: '13px'
                    }}>{props.name}</span>
                </span>
            </a>

        </li>
    </>
}