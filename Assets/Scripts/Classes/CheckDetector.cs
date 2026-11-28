using System;
using Assets.Scripts.Classes.GameClasses;
using Assets.Scripts.Enums;
using Assets.Scripts.Structs;
using UnityEngine;

namespace Assets.Scripts.Classes
{
    public static partial class Utility
    {
        public static void GetKing( PlayerTurn turn,Span<PieceInfo> pieces,ref PieceInfo targetKing )
        {
            switch (turn)
            {
                case PlayerTurn.BlackPlayer:
                {
                    for (byte i = 0; i < pieces.Length; i++)
                        if (pieces[i].Color == PieceColor.Black && pieces[i].MaterialValue == 0)
                            targetKing = pieces[i];
                    break;
                }
                case PlayerTurn.WhitePlayer:
                {
                    for (byte i = 0; i < pieces.Length; i++)
                        if (pieces[i].Color == PieceColor.White && pieces[i].MaterialValue == 0)
                            targetKing = pieces[i];
                    break;
                }
                default:
                    break;
            }

        }
        public static byte IsAttackedByKnights(in Vector2Int kingPos, in Vector2Int knightPos)
        {
            byte count = 0;
            if (knightPos.x == kingPos.x + 2 && knightPos.y == kingPos.y + 1) count++;
            if (knightPos.x == kingPos.x + 2 && knightPos.y == kingPos.y - 1) count++;
            if (knightPos.x == kingPos.x - 2 && knightPos.y == kingPos.y + 1) count++;
            if (knightPos.x == kingPos.x - 2 && knightPos.y == kingPos.y - 1) count++;
            if (knightPos.x == kingPos.x + 1 && knightPos.y == kingPos.y + 2) count++;
            if (knightPos.x == kingPos.x + 1 && knightPos.y == kingPos.y - 2) count++;
            if (knightPos.x == kingPos.x - 1 && knightPos.y == kingPos.y + 2) count++;
            if (knightPos.x == kingPos.x - 1 && knightPos.y == kingPos.y - 2) count++;
            return count;
        }

        public static byte IsAttackedByBishops(in PieceInfo king, in PieceInfo bishop, in Span<PieceInfo> pieces)
        {
            var size = pieces.Length;
            byte found = 0;
            if (size == 0) return 0;
            var kingPos = king.Position;
            var bishopPos = bishop.Position;
            var diagonal = Math.Abs(kingPos.x - bishopPos.x) - Math.Abs(kingPos.y - bishopPos.y);
            if (diagonal == 0) // the bishop is on the same diagonal as the king
            {
                if (bishopPos.x - kingPos.x == bishopPos.y - kingPos.y) // bishop is in top right of the king
                {
                    for (byte i = 0; i < size; i++)
                    {
                        var piece = pieces[i];
                         if(piece.Position==kingPos)continue;
                        var x = piece.Position.x;
                        var y = piece.Position.y;
                        if (piece.Color != king.Color) continue; // found a friendly piece
                        if (x - kingPos.x != y - kingPos.y) continue; // the friendly piece is on the same diagonal as the king
                        if (x > kingPos.x && x < bishopPos.x && y > kingPos.y && y < bishopPos.y) // it is between the king and the bishop
                        {
                            found++;
                            break;
                        }
                        if (x < kingPos.x && x > bishopPos.x && y < kingPos.y &&
                            y > bishopPos.y) // it is between the king and the bishop
                        {
                            found++;
                            break;
                        }
                    }
                }

                if (bishopPos.x - kingPos.x == kingPos.y - bishopPos.y) // bishop is in down right of the king
                {
                    for (byte i = 0; i < size; i++)
                    {
                        var piece = pieces[i];
                         if(piece.Position==kingPos)continue;
                        var x = piece.Position.x;
                        var y = piece.Position.y;
                        if (piece.Color != king.Color) continue; // found a friendly piece
                        if (x - kingPos.x != kingPos.y - y) continue; // the friendly piece is on the same diagonal as the king
                        if (x > kingPos.x && x < bishopPos.x && y < kingPos.y &&
                            y > bishopPos.y) // it is between the king and the bishop
                        {
                            found++;
                            break;
                        }
                        if (x < kingPos.x && x > bishopPos.x && y > kingPos.y &&
                            y < bishopPos.y) // it is between the king and the bishop
                        {
                            found++;
                            break;
                        }
                    }
                }

                /*if (kingPos.x - bishopPos.x == kingPos.y - bishopPos.y) // bishop is in down left of the king
                {
                    for (byte i = 0; i < size; i++)
                    {
                        var piece = pieces[i];
                         if(piece.Position==kingPos)continue;
                        var x = piece.Position.x;
                        var y = piece.Position.y;
                        if (piece.Color == king.Color) // found a friendly piece
                        {
                            if (kingPos.x - x ==
                                kingPos.y - y) // the friendly piece is on the same diagonal as the king
                            {
                                if (x < kingPos.x && x > bishopPos.x && y < kingPos.y &&
                                    y > bishopPos.y) // it is between the king and the bishop
                                {
                                    break;
                                }
                            }
                        }
                    }

                    count++;
                }*/

                /*if (kingPos.x - bishopPos.x == bishopPos.y - kingPos.y) // bishop is in top right of the king
                {
                    for (byte i = 0; i < size; i++)
                    {
                        var piece = pieces[i];
                         if(piece.Position==kingPos)continue;
                        var x = piece.Position.x;
                        var y = piece.Position.y;
                        if (piece.Color != king.Color) continue; // found a friendly piece
                        if (kingPos.x - x != y - kingPos.y) continue; // the friendly piece is on the same diagonal as the king
                        if (x < kingPos.x && x > bishopPos.x && y > kingPos.y &&
                            y < bishopPos.y) // it is between the king and the bishop
                        {
                            break;
                        }
                    }

                    count++;
                }*/
            }

            return found == 0 ? (byte)1 : (byte)0;
        }

        public static byte IsAttackedByQueens(in PieceInfo kingPos, in PieceInfo queenPos, Span<PieceInfo> pieces)
        {
            var diagonal=IsAttackedByBishops(kingPos, queenPos, pieces);
            var linear = IsAttackedByRooks(kingPos, queenPos, pieces);
            return (byte)(diagonal + linear);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kingPos">as the name suggests , it is the king's position</param>
        /// <param name="pawnPos">as the name suggests , it is the pawn's position</param>
        /// <param name="pieceColor">this is the color of the pawn , not the color of the king</param>
        /// <returns></returns>
        public static byte IsAttackedByPawns(in Vector2Int kingPos, in Vector2Int pawnPos, in PieceColor pieceColor)
        {
            var yDir = pieceColor == PieceColor.White ? 1 : -1;

            // Check if the vertical distance is exactly 1 in the pawn's forward direction
            var correctY = kingPos.y - pawnPos.y == yDir;

            // Check if the horizontal distance is exactly 1 (either side)
            var correctX = Math.Abs(kingPos.x - pawnPos.x) == 1;

            // Return 1 if both conditions are met, 0 otherwise
            return (byte)(correctX && correctY ? 1 : 0);
        }

        public static byte IsAttackedByRooks(in PieceInfo king, in PieceInfo rook, Span<PieceInfo> pieces)
        {
            var size = pieces.Length;
            if (size == 0) return 0;
            byte found = 0; // if a friendly piece was found we increment
            var kingPos = king.Position;
            var rookPos = rook.Position;
            if (kingPos.x == rookPos.x)

            {
                var kingY = king.Position.y;
                var rookY = rook.Position.y;
                if (kingY > rookY) // if the rook is behind the king
                {
                    for (byte i=0; i < size; i++)
                    {
                        
                        var piece = pieces[i];
                        if (piece.Position == kingPos || piece.Position == rookPos) continue;
                        if (piece.Color == king.Color && (piece.Position.x == rookPos.x && piece.Position.y < kingY &&
                                                          piece.Position.y > rookY))
                        {
                            found++;
                            break; //if we found a friendly piece that covering the king from behind , a piece that sits between the king and the rook}
                        }
                    }

                    
                }

                if (kingY < rookY) // if the rook is in front of the king
                {
                    for (byte i=0; i < size; i++)
                    {
                        var piece = pieces[i];
                        if (piece.Position == kingPos || piece.Position == rookPos) continue;

                        if (piece.Color == king.Color && (piece.Position.x == rookPos.x &&
                                                          piece.Position.y > kingY && piece.Position.y < rookY))
                        {
                            found++;
                            break; //if we found a friendly piece that covering the king from the front , a piece that sits between the king and the rook}
                        }
                    }

                    
                }
            }
            if (kingPos.y == rookPos.y)

            {
                var kingX = king.Position.x;
                var rookX = rook.Position.x;
                if (kingX > rookX) // if the rook is in the left of the king
                {
                    for (byte i=0; i < size; i++)
                    {
                        var piece = pieces[i];
                        if (piece.Position == kingPos || piece.Position == rookPos) continue;
                        if (piece.Color == king.Color && (piece.Position.y == rookPos.y && piece.Position.x > kingX &&
                                                          piece.Position.x < rookX))
                        {
                            found++;
                            break; //if we found a friendly piece that covering the king from left , a piece that sits between the king and the rook}
                        }
                    }

                    
                }

                if (kingX < rookX) // if the rook is in the right of the king
                {
                    for (byte i=0; i < size; i++)
                    {
                        var piece = pieces[i];
                        if (piece.Position == kingPos || piece.Position == rookPos) continue;

                        if (piece.Color == king.Color && (piece.Position.y == rookPos.y && piece.Position.x < kingX &&
                                                          piece.Position.x > rookX))
                        {
                            found++;
                            break; //if we found a friendly piece that covering the king from right , a piece that sits between the king and the rook}
                        }
                    }

                    
                }
            }
            return found == 0 ? (byte)1 : (byte)0;
        }
    }
}