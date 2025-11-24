import {
    Body1Strong,
    Field,
    Menu,
    MenuButton,
    MenuDivider,
    MenuItem,
    MenuItemCheckbox,
    MenuItemRadio,
    MenuList,
    MenuPopover,
    MenuTrigger,
    SearchBox,
    Tooltip
} from "@fluentui/react-components";
import { Dismiss16Regular } from "@fluentui/react-icons";
import { useEffect, useState } from "react";
import ErrorState from "./ErrorState";

export default function FilterButton({
    options,
    mapOptionLabel,
    mapOptionKey,
    mapIcon,
    text,
    multiselect,
    header,
    icon,
    selectedOptions,
    onSelectionChange,
}) {
    const [internalSelection, setInternalSelection] = useState({ values: [] });
    const [filteredOptions, setFilteredOptions] = useState([]);
    const [search, setSearch] = useState(null);
    const activeSelection = selectedOptions || internalSelection;

    const handleSelectionChange = (_, { name, checkedItems }) => {
        setInternalSelection({ [name]: checkedItems });
        onSelectionChange?.(checkedItems);
    };

    const getDisplayText = (selected, maxSize = Infinity) => {
        if (selected.length === 0) return header;

        let displayText = '';
        let remainingItems = selected.length;

        for (let i = 0; i < selected.length; i++) {
            const item = selected[i];
            let tempText;

            if (i === selected.length - remainingItems && remainingItems === 1) {
                tempText = displayText ? `${displayText} e ${item}` : item;
            } else {
                tempText = displayText ? `${displayText}, ${item}` : item;
            }

            if (tempText.length <= maxSize) {
                displayText = tempText;
                remainingItems--;
            } else {
                break;
            }
        }

        if (!displayText) return `${selected.length} selecionado(s)`;

        if (remainingItems > 0) {
            displayText += ` e mais ${remainingItems}`;
        }

        return displayText;
    };

    useEffect(() => {
        if (options) {
            const newItems = options.filter(item => search ? text?.(item)?.toLowerCase()?.indexOf(search.toLowerCase()) !== -1 : true)
            setFilteredOptions(newItems);
        }
    }, [options, search]);

    return (
        <Menu
            checkedValues={activeSelection}
            onCheckedValueChange={handleSelectionChange}
            onOpenChange={() => setSearch(null)}
            positioning={'below-end'}
        >
            <MenuTrigger>
                <Tooltip
                    withArrow
                    appearance="inverted"
                    content={activeSelection.values.length > 0 ? `Filtrando por: ${getDisplayText(activeSelection.values.map((item, index) => text?.(item) || index.toString()), 50)}` : `Filtrar por ${header}`}
                    relationship="label"
                    hideDelay={1000}>
                    <MenuButton
                        appearance={activeSelection.values.length > 0 ? 'secondary' : 'subtle'}
                        icon={icon}>
                        <Body1Strong
                            truncate
                            wrap={false}
                        >{getDisplayText(activeSelection.values.map((item, index) => text?.(item) || index.toString()), 25)}</Body1Strong>
                    </MenuButton>
                </Tooltip>
            </MenuTrigger>
            <MenuPopover>
                {options?.length > 10 && <Field role="search">
                    <SearchBox
                        dismiss={''}
                        role="searchbox"
                        aria-autocomplete="none"
                        appearance="filled-darker"
                        placeholder="Buscar"
                        value={search}
                        onChange={(_, data) => setSearch(data.value)}
                    />
                </Field>}

                {options?.length > 10 && <MenuDivider />}

                {search && filteredOptions.length === 0 && <ErrorState message={'Nenhum resultado'} subtitle={' '} errorCode={'empty'} />}

                <MenuList
                    style={{
                        maxHeight: 'min(310px, calc(100vh - 200px))',
                        overflowY: 'auto',
                        overflowX: 'hidden',
                    }}

                >
                    {options && (
                        multiselect
                            ? filteredOptions.map((item, index) => (
                                <MenuItemCheckbox
                                    key={mapOptionKey?.(item) || index}
                                    name="values"
                                    icon={mapIcon?.(item)}
                                    value={item}>
                                    {mapOptionLabel?.(item) || <div>{JSON.stringify(item)}</div>}
                                </MenuItemCheckbox>
                            ))
                            : filteredOptions.map((item, index) => (
                                <MenuItemRadio
                                    key={mapOptionKey?.(item) || index}
                                    name="values"
                                    icon={mapIcon?.(item)}
                                    value={item}>
                                    {mapOptionLabel?.(item) || <div>{JSON.stringify(item)}</div>}
                                </MenuItemRadio>
                            ))
                    )}

                </MenuList>

                <MenuDivider />

                <MenuItem
                    disabled={activeSelection.values.length <= 0}
                    onClick={(e) => handleSelectionChange(e, { name: "values", checkedItems: [] })}
                    icon={<Dismiss16Regular />}
                >Limpar seleção</MenuItem>

            </MenuPopover>
        </Menu >
    );
}
