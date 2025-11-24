import { useEffect, useRef, EffectCallback, DependencyList } from 'react';

/**
 * Hook personalizado que ignora a execução na primeira renderização,
 * mas executa o efeito em renderizações subsequentes quando as dependências mudam.
 *
 * @param effect - Função de efeito a ser executada.
 * @param dependencies - Lista de dependências para o useEffect.
 */
export const useEffectSkipInitial = (effect: EffectCallback, dependencies: DependencyList) => {
    const isFirstRender = useRef(true);

    useEffect(() => {
        if (isFirstRender.current) {
            isFirstRender.current = false;
            return;
        }
        return effect();
    }, dependencies);
};
