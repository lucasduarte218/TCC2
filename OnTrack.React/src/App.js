import { useState } from 'react';
import { Routes, Route, useNavigate, } from "react-router-dom";

import { FluentProvider } from "@fluentui/react-components";
import { createLightTheme, createDarkTheme } from '@fluentui/react-components';

import { HTML5Backend } from 'react-dnd-html5-backend'
import { DndProvider } from 'react-dnd'

import {
  HomePage,
  LoginPage,
  Logout,
  RequestPasswordResetPage,
  PrivacyPolicePage,
  ResetPasswordPage,
  LoadingPage,
  ToastProvider,
} from 'components/export';

import utils from 'utils/Utils';
import './App.css'
import DragItemPreview from 'components/UtilsComponents/DragItemPreview';

const vaiVuadoTheme = {
  10: "#060200",
  20: "#231407",
  30: "#3B1E0C",
  40: "#4E260F",
  50: "#632E0F",
  60: "#783710",
  70: "#8D3F10",
  80: "#A4480F",
  90: "#BA510D",
  100: "#D2590A",
  110: "#E96305",
  120: "#FF6D09",
  130: "#FF8944",
  140: "#FFA16C",
  150: "#FFB890",
  160: "#FFCDB2"
};

const lightTheme = {
  ...createLightTheme(vaiVuadoTheme),
};

const darkTheme = {
  ...createDarkTheme(vaiVuadoTheme),
};

lightTheme.colorBrandForeground1 = darkTheme.colorBrandForeground1 = vaiVuadoTheme[110];
lightTheme.colorBrandForeground1 = darkTheme.colorBrandForeground2 = vaiVuadoTheme[120];

function App() {

  const isDarkMode = () => window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;

  const getTheme = () => {
    let savedTheme = utils.getData("theme", localStorage)
    var theme;
    if (savedTheme) {
      theme = savedTheme === 'light' ? lightTheme : darkTheme;
    }
    else {
      theme = isDarkMode() ? darkTheme : lightTheme
    }
    return theme
  }

  const [token, setToken] = useState(utils.getAuthData() ?? null);
  const [userData, setUserData] = useState(utils.getUserDataFromCache());
  const [theme, setTheme] = useState(getTheme());
  const navigate = useNavigate();



  if (window.matchMedia) {
    var colorSchemeQuery = window.matchMedia('(prefers-color-scheme: dark)');
    colorSchemeQuery.addEventListener('change', () => {
      setTheme(getTheme());
    });
  }

  const onThemeChanged = (theme) => {
    setTheme(getTheme());
  }

  const handleCacheUpdated = (data) => {
    setUserData(data);
  }

  const handleLoginSuccess = (token) => {
    setToken(token);
    navigate("/");
  }
  const handleLogout = () => {
    setToken(null);
    utils.saveUserDataOnCache(null);
    navigate("/login");
  }
  return (
    <FluentProvider theme={theme}>
      <DndProvider backend={HTML5Backend}>
        <DragItemPreview />
        <ToastProvider>
          <div>
            <style>{`body { background-color: ${theme.colorNeutralBackground1}; }`}</style>
            <Routes>
              <Route path='/*' element={<HomePage onThemeChanged={onThemeChanged} userData={userData} />} />
              <Route path="/" element={<LoadingPage token={token} onCacheUpdated={handleCacheUpdated} />} />
              <Route path="/login" element={<LoginPage onLoginSuccess={handleLoginSuccess} />} />
              <Route path="/logout" element={<Logout onLogout={handleLogout} />} />
              <Route path='/request-password-reset' element={<RequestPasswordResetPage />} />
              <Route path='/reset-password' element={<ResetPasswordPage />} />
              <Route path='/privacy' element={<PrivacyPolicePage />} />
            </Routes>
          </div>
        </ToastProvider>
      </DndProvider>
    </FluentProvider>
  );
}

export default App;