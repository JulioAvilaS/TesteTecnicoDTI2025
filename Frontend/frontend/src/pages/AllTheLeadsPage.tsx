// src/pages/AllTheLeadsPage.tsx

import React, { useState } from 'react';
import LeadsInfo from '../components/LeadsInfo'; 
import './AllTheLeadsPage.css'; // Para os estilos da página e botões

const TABS = {
    INVITED: 'invited',
    ACCEPTED: 'accepted',
} as const; // O 'as const' garante que os valores sejam strings literais

type ViewType = typeof TABS.INVITED | typeof TABS.ACCEPTED;

const AllTheLeadsPage: React.FC = () => {
    // Estado para controlar qual lista está ativa
    const [currentView, setCurrentView] = useState<ViewType>(TABS.INVITED);
    
    // Determina qual lista renderizar
    const isInvitedList = currentView === TABS.INVITED;

    return (
        <div className="dashboard-container">
            <h1>Gerenciamento de Leads</h1>

            {/* Botoeira de Alternância */}
            <div className="tab-buttons">
                <button
                    className={isInvitedList ? 'active' : ''}
                    onClick={() => setCurrentView(TABS.INVITED)}
                >
                    Leads Convidados
                </button>
                <button
                    className={!isInvitedList ? 'active' : ''}
                    onClick={() => setCurrentView(TABS.ACCEPTED)}
                >
                    Leads Aceitos
                </button>
            </div>

            {/* Renderização do Componente de Lista */}
            <div className="lead-content">
                {/* O LeadsInfo é reutilizado, a prop 'isInvitedList' define o endpoint de busca */}
                <LeadsInfo 
                    isInvitedList={isInvitedList}
                />
            </div>
        </div>
    );
};

export default AllTheLeadsPage;