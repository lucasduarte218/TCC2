import { useEffect, useRef } from 'react';

const usePageTitle = (title: string, showAppTitle: boolean = true) => {
    const defaultTitle = useRef(document.title);

    useEffect(() => {
        if (title) {
            document.title = showAppTitle ? `${title} - Vai Vuado` : title;
        }
        else {
            document.title = defaultTitle.current;
        }
        return () => {
            document.title = defaultTitle.current;
        };
    }, [title]);
};

export default usePageTitle;
