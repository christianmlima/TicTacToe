import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { getHistory } from '../api/games'
import { styles } from './HistoryPage.styles'

const PAGE_SIZE = 15

export default function HistoryPage() {
  const [page, setPage] = useState(1)

  const { data, isLoading } = useQuery({
    queryKey: ['history', page],
    queryFn: () => getHistory(page, PAGE_SIZE),
    placeholderData: prev => prev,
  })

  const items = data?.items ?? []
  const totalPages = Math.max(1, Math.ceil((data?.total ?? 0) / PAGE_SIZE))
  const fmt = (iso: string) => new Date(iso).toLocaleString('pt-BR')

  return (
    <div className={styles.page}>
      <h1 className={styles.title}>Histórico de Partidas</h1>

      {isLoading ? (
        <p className={styles.center}>Carregando…</p>
      ) : items.length === 0 ? (
        <p className={styles.center}>Nenhuma partida finalizada ainda.</p>
      ) : (
        <>
          <table className={styles.table}>
            <thead>
              <tr>
                <th className={styles.th}>Jogador X</th>
                <th className={styles.th}>Jogador O</th>
                <th className={styles.th}>Resultado</th>
                <th className={styles.th}>Data</th>
              </tr>
            </thead>
            <tbody>
              {items.map(g => (
                <tr key={g.id}>
                  <td className={styles.td}>{g.player1Name}</td>
                  <td className={styles.td}>{g.player2Name ?? '—'}</td>
                  <td className={styles.result(g.isDraw, !!g.winnerName)}>
                    {g.isDraw ? 'Empate' : g.winnerName ? `${g.winnerName} venceu` : '—'}
                  </td>
                  <td className={styles.td}>{g.finishedAt ? fmt(g.finishedAt) : '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>

          <div className={styles.pagination}>
            <button
              className={styles.pageBtn}
              onClick={() => setPage(p => Math.max(1, p - 1))}
              disabled={page === 1}
            >
              ← Anterior
            </button>
            <span className={styles.pageInfo}>{page} / {totalPages}</span>
            <button
              className={styles.pageBtn}
              onClick={() => setPage(p => Math.min(totalPages, p + 1))}
              disabled={page === totalPages}
            >
              Próxima →
            </button>
          </div>
        </>
      )}
    </div>
  )
}
