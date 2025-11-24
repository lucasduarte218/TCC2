import {
    Input,
    Button,
} from '@fluentui/react-components'
import {
    Search16Regular
} from "@fluentui/react-icons";
import { useState } from 'react';

export default function SearchBox({ onQuerySubmitted, ...props }) {

    const [query, setQuery] = useState("");

    const onQueryChanged = (e) => {
        e.preventDefault();
        setQuery(e.target.value);
        props.onQueryChanged?.({
            oldText: query,
            newValue: e.target.value
        });
    }

    const onSubmit = (e) => {
        e.preventDefault();
        onQuerySubmitted?.({
            query: query
        })
    }

    return (
        <form onSubmit={onSubmit}
            {...props}>
            {!props.disabled &&
                <Input
                    {...props}
                    type='search'
                    maxLength={80}
                    value={query}
                    onChange={onQueryChanged}
                    appearance='filled-lighter'
                    placeholder={props.placeholder}
                    contentAfter={<Button type='submit'
                        appearance='subtle'
                        icon={<Search16Regular />} />}
                />}
        </form>
    )
}