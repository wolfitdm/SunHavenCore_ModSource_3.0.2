// Decompiled with JetBrains decompiler
// Type: Mirror.GeneratedNetworkCode
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Runtime.InteropServices;
using UnityEngine;
using Wish;

#nullable disable
namespace Mirror;

[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
public static class GeneratedNetworkCode
{
  public static ReadyMessage _Read_Mirror\u002EReadyMessage(NetworkReader reader)
  {
    return new ReadyMessage();
  }

  public static void _Write_Mirror\u002EReadyMessage(NetworkWriter writer, ReadyMessage value)
  {
  }

  public static NotReadyMessage _Read_Mirror\u002ENotReadyMessage(NetworkReader reader)
  {
    return new NotReadyMessage();
  }

  public static void _Write_Mirror\u002ENotReadyMessage(NetworkWriter writer, NotReadyMessage value)
  {
  }

  public static AddPlayerMessage _Read_Mirror\u002EAddPlayerMessage(NetworkReader reader)
  {
    return new AddPlayerMessage();
  }

  public static void _Write_Mirror\u002EAddPlayerMessage(
    NetworkWriter writer,
    AddPlayerMessage value)
  {
  }

  public static PlayerInitializedMessage _Read_Mirror\u002EPlayerInitializedMessage(
    NetworkReader reader)
  {
    return new PlayerInitializedMessage();
  }

  public static void _Write_Mirror\u002EPlayerInitializedMessage(
    NetworkWriter writer,
    PlayerInitializedMessage value)
  {
  }

  public static PlayerFinishedLoadingMessage _Read_Mirror\u002EPlayerFinishedLoadingMessage(
    NetworkReader reader)
  {
    return new PlayerFinishedLoadingMessage();
  }

  public static void _Write_Mirror\u002EPlayerFinishedLoadingMessage(
    NetworkWriter writer,
    PlayerFinishedLoadingMessage value)
  {
  }

  public static WorldDataMessage _Read_Mirror\u002EWorldDataMessage(NetworkReader reader)
  {
    return new WorldDataMessage()
    {
      worldData = reader.ReadBytesAndSize()
    };
  }

  public static void _Write_Mirror\u002EWorldDataMessage(
    NetworkWriter writer,
    WorldDataMessage value)
  {
    writer.WriteBytesAndSize(value.worldData);
  }

  public static PlayerEnteredWorld _Read_Mirror\u002EPlayerEnteredWorld(NetworkReader reader)
  {
    return new PlayerEnteredWorld()
    {
      playerID = reader.ReadInt()
    };
  }

  public static void _Write_Mirror\u002EPlayerEnteredWorld(
    NetworkWriter writer,
    PlayerEnteredWorld value)
  {
    writer.WriteInt(value.playerID);
  }

  public static SceneMessage _Read_Mirror\u002ESceneMessage(NetworkReader reader)
  {
    return new SceneMessage()
    {
      sceneName = reader.ReadString(),
      sceneOperation = GeneratedNetworkCode._Read_Mirror\u002ESceneOperation(reader),
      customHandling = reader.ReadBool()
    };
  }

  public static SceneOperation _Read_Mirror\u002ESceneOperation(NetworkReader reader)
  {
    return (SceneOperation) NetworkReaderExtensions.ReadByte(reader);
  }

  public static void _Write_Mirror\u002ESceneMessage(NetworkWriter writer, SceneMessage value)
  {
    writer.WriteString(value.sceneName);
    GeneratedNetworkCode._Write_Mirror\u002ESceneOperation(writer, value.sceneOperation);
    writer.WriteBool(value.customHandling);
  }

  public static void _Write_Mirror\u002ESceneOperation(NetworkWriter writer, SceneOperation value)
  {
    NetworkWriterExtensions.WriteByte(writer, (byte) value);
  }

  public static CommandMessage _Read_Mirror\u002ECommandMessage(NetworkReader reader)
  {
    return new CommandMessage()
    {
      netId = reader.ReadUInt(),
      componentIndex = NetworkReaderExtensions.ReadByte(reader),
      functionHash = reader.ReadInt(),
      payload = reader.ReadBytesAndSizeSegment()
    };
  }

  public static void _Write_Mirror\u002ECommandMessage(NetworkWriter writer, CommandMessage value)
  {
    writer.WriteUInt(value.netId);
    NetworkWriterExtensions.WriteByte(writer, value.componentIndex);
    writer.WriteInt(value.functionHash);
    writer.WriteBytesAndSizeSegment(value.payload);
  }

  public static RpcMessage _Read_Mirror\u002ERpcMessage(NetworkReader reader)
  {
    return new RpcMessage()
    {
      netId = reader.ReadUInt(),
      componentIndex = NetworkReaderExtensions.ReadByte(reader),
      functionHash = reader.ReadInt(),
      payload = reader.ReadBytesAndSizeSegment()
    };
  }

  public static void _Write_Mirror\u002ERpcMessage(NetworkWriter writer, RpcMessage value)
  {
    writer.WriteUInt(value.netId);
    NetworkWriterExtensions.WriteByte(writer, value.componentIndex);
    writer.WriteInt(value.functionHash);
    writer.WriteBytesAndSizeSegment(value.payload);
  }

  public static SpawnMessage _Read_Mirror\u002ESpawnMessage(NetworkReader reader)
  {
    return new SpawnMessage()
    {
      netId = reader.ReadUInt(),
      isLocalPlayer = reader.ReadBool(),
      isOwner = reader.ReadBool(),
      sceneId = reader.ReadULong(),
      assetId = reader.ReadGuid(),
      position = reader.ReadVector3(),
      rotation = reader.ReadQuaternion(),
      scale = reader.ReadVector3(),
      payload = reader.ReadBytesAndSizeSegment()
    };
  }

  public static void _Write_Mirror\u002ESpawnMessage(NetworkWriter writer, SpawnMessage value)
  {
    writer.WriteUInt(value.netId);
    writer.WriteBool(value.isLocalPlayer);
    writer.WriteBool(value.isOwner);
    writer.WriteULong(value.sceneId);
    writer.WriteGuid(value.assetId);
    writer.WriteVector3(value.position);
    writer.WriteQuaternion(value.rotation);
    writer.WriteVector3(value.scale);
    writer.WriteBytesAndSizeSegment(value.payload);
  }

  public static ChangeOwnerMessage _Read_Mirror\u002EChangeOwnerMessage(NetworkReader reader)
  {
    return new ChangeOwnerMessage()
    {
      netId = reader.ReadUInt(),
      isOwner = reader.ReadBool(),
      isLocalPlayer = reader.ReadBool()
    };
  }

  public static void _Write_Mirror\u002EChangeOwnerMessage(
    NetworkWriter writer,
    ChangeOwnerMessage value)
  {
    writer.WriteUInt(value.netId);
    writer.WriteBool(value.isOwner);
    writer.WriteBool(value.isLocalPlayer);
  }

  public static ObjectSpawnStartedMessage _Read_Mirror\u002EObjectSpawnStartedMessage(
    NetworkReader reader)
  {
    return new ObjectSpawnStartedMessage();
  }

  public static void _Write_Mirror\u002EObjectSpawnStartedMessage(
    NetworkWriter writer,
    ObjectSpawnStartedMessage value)
  {
  }

  public static ObjectSpawnFinishedMessage _Read_Mirror\u002EObjectSpawnFinishedMessage(
    NetworkReader reader)
  {
    return new ObjectSpawnFinishedMessage();
  }

  public static void _Write_Mirror\u002EObjectSpawnFinishedMessage(
    NetworkWriter writer,
    ObjectSpawnFinishedMessage value)
  {
  }

  public static ObjectDestroyMessage _Read_Mirror\u002EObjectDestroyMessage(NetworkReader reader)
  {
    return new ObjectDestroyMessage()
    {
      netId = reader.ReadUInt()
    };
  }

  public static void _Write_Mirror\u002EObjectDestroyMessage(
    NetworkWriter writer,
    ObjectDestroyMessage value)
  {
    writer.WriteUInt(value.netId);
  }

  public static ObjectHideMessage _Read_Mirror\u002EObjectHideMessage(NetworkReader reader)
  {
    return new ObjectHideMessage()
    {
      netId = reader.ReadUInt()
    };
  }

  public static void _Write_Mirror\u002EObjectHideMessage(
    NetworkWriter writer,
    ObjectHideMessage value)
  {
    writer.WriteUInt(value.netId);
  }

  public static EntityStateMessage _Read_Mirror\u002EEntityStateMessage(NetworkReader reader)
  {
    return new EntityStateMessage()
    {
      netId = reader.ReadUInt(),
      payload = reader.ReadBytesAndSizeSegment()
    };
  }

  public static void _Write_Mirror\u002EEntityStateMessage(
    NetworkWriter writer,
    EntityStateMessage value)
  {
    writer.WriteUInt(value.netId);
    writer.WriteBytesAndSizeSegment(value.payload);
  }

  public static NetworkPingMessage _Read_Mirror\u002ENetworkPingMessage(NetworkReader reader)
  {
    return new NetworkPingMessage()
    {
      clientTime = reader.ReadDouble()
    };
  }

  public static void _Write_Mirror\u002ENetworkPingMessage(
    NetworkWriter writer,
    NetworkPingMessage value)
  {
    writer.WriteDouble(value.clientTime);
  }

  public static NetworkPongMessage _Read_Mirror\u002ENetworkPongMessage(NetworkReader reader)
  {
    return new NetworkPongMessage()
    {
      clientTime = reader.ReadDouble(),
      serverTime = reader.ReadDouble()
    };
  }

  public static void _Write_Mirror\u002ENetworkPongMessage(
    NetworkWriter writer,
    NetworkPongMessage value)
  {
    writer.WriteDouble(value.clientTime);
    writer.WriteDouble(value.serverTime);
  }

  public static void _Write_Wish\u002EDamageInfo(NetworkWriter writer, DamageInfo value)
  {
    if (value == null)
    {
      writer.WriteBool(false);
    }
    else
    {
      writer.WriteBool(true);
      writer.WriteFloat(value.damage);
      GeneratedNetworkCode._Write_Wish\u002EDamageType(writer, value.damageType);
      GeneratedNetworkCode._Write_Wish\u002EHitType(writer, value.hitType);
      GeneratedNetworkCode._Write_Wish\u002EWeaponType(writer, value.weaponType);
      writer.WriteVector3(value.hitPoint);
      writer.WriteVector3(value.direction);
      writer.WriteFloat(value.knockBack);
      writer.WriteTransform(value.sender);
      writer.WriteBool(value.crit);
      writer.WriteBool(value.stun);
      writer.WriteBool(value.trueDamage);
      writer.WriteBool(value.dodge);
      writer.WriteBool(value.canReflect);
    }
  }

  public static void _Write_Wish\u002EDamageType(NetworkWriter writer, DamageType value)
  {
    writer.WriteInt((int) value);
  }

  public static void _Write_Wish\u002EHitType(NetworkWriter writer, HitType value)
  {
    writer.WriteInt((int) value);
  }

  public static void _Write_Wish\u002EWeaponType(NetworkWriter writer, WeaponType value)
  {
    writer.WriteInt((int) value);
  }

  public static DamageInfo _Read_Wish\u002EDamageInfo(NetworkReader reader)
  {
    if (!reader.ReadBool())
      return (DamageInfo) null;
    return new DamageInfo()
    {
      damage = reader.ReadFloat(),
      damageType = GeneratedNetworkCode._Read_Wish\u002EDamageType(reader),
      hitType = GeneratedNetworkCode._Read_Wish\u002EHitType(reader),
      weaponType = GeneratedNetworkCode._Read_Wish\u002EWeaponType(reader),
      hitPoint = reader.ReadVector3(),
      direction = reader.ReadVector3(),
      knockBack = reader.ReadFloat(),
      sender = reader.ReadTransform(),
      crit = reader.ReadBool(),
      stun = reader.ReadBool(),
      trueDamage = reader.ReadBool(),
      dodge = reader.ReadBool(),
      canReflect = reader.ReadBool()
    };
  }

  public static DamageType _Read_Wish\u002EDamageType(NetworkReader reader)
  {
    return (DamageType) reader.ReadInt();
  }

  public static HitType _Read_Wish\u002EHitType(NetworkReader reader) => (HitType) reader.ReadInt();

  public static WeaponType _Read_Wish\u002EWeaponType(NetworkReader reader)
  {
    return (WeaponType) reader.ReadInt();
  }

  public static void _Write_Direction(NetworkWriter writer, Direction value)
  {
    writer.WriteInt((int) value);
  }

  public static void _Write_Wish\u002EAIState(NetworkWriter writer, AIState value)
  {
    writer.WriteInt((int) value);
  }

  public static Direction _Read_Direction(NetworkReader reader) => (Direction) reader.ReadInt();

  public static AIState _Read_Wish\u002EAIState(NetworkReader reader) => (AIState) reader.ReadInt();

  public static AnimalSyncData _Read_Wish\u002EAnimalSyncData(NetworkReader reader)
  {
    return new AnimalSyncData()
    {
      position = reader.ReadVector3(),
      randomID = reader.ReadFloat(),
      wanderTime = reader.ReadFloat()
    };
  }

  public static void _Write_Wish\u002EAnimalSyncData(NetworkWriter writer, AnimalSyncData value)
  {
    writer.WriteVector3(value.position);
    writer.WriteFloat(value.randomID);
    writer.WriteFloat(value.wanderTime);
  }

  public static void _Write_Wish\u002EMoneySource(NetworkWriter writer, MoneySource value)
  {
    writer.WriteInt((int) value);
  }

  public static MoneySource _Read_Wish\u002EMoneySource(NetworkReader reader)
  {
    return (MoneySource) reader.ReadInt();
  }

  public static void _Write_Wish\u002EPickup\u002FBounceAnimation(
    NetworkWriter writer,
    Pickup.BounceAnimation value)
  {
    writer.WriteInt((int) value);
  }

  public static Pickup.BounceAnimation _Read_Wish\u002EPickup\u002FBounceAnimation(
    NetworkReader reader)
  {
    return (Pickup.BounceAnimation) reader.ReadInt();
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  public static void InitReadWriters()
  {
    Writer<byte>.write = new Action<NetworkWriter, byte>(NetworkWriterExtensions.WriteByte);
    Writer<byte?>.write = new Action<NetworkWriter, byte?>(NetworkWriterExtensions.WriteByteNullable);
    Writer<sbyte>.write = new Action<NetworkWriter, sbyte>(NetworkWriterExtensions.WriteSByte);
    Writer<sbyte?>.write = new Action<NetworkWriter, sbyte?>(NetworkWriterExtensions.WriteSByteNullable);
    Writer<char>.write = new Action<NetworkWriter, char>(NetworkWriterExtensions.WriteChar);
    Writer<char?>.write = new Action<NetworkWriter, char?>(NetworkWriterExtensions.WriteCharNullable);
    Writer<bool>.write = new Action<NetworkWriter, bool>(NetworkWriterExtensions.WriteBool);
    Writer<bool?>.write = new Action<NetworkWriter, bool?>(NetworkWriterExtensions.WriteBoolNullable);
    Writer<short>.write = new Action<NetworkWriter, short>(NetworkWriterExtensions.WriteShort);
    Writer<short?>.write = new Action<NetworkWriter, short?>(NetworkWriterExtensions.WriteShortNullable);
    Writer<ushort>.write = new Action<NetworkWriter, ushort>(NetworkWriterExtensions.WriteUShort);
    Writer<ushort?>.write = new Action<NetworkWriter, ushort?>(NetworkWriterExtensions.WriteUShortNullable);
    Writer<int>.write = new Action<NetworkWriter, int>(NetworkWriterExtensions.WriteInt);
    Writer<int?>.write = new Action<NetworkWriter, int?>(NetworkWriterExtensions.WriteIntNullable);
    Writer<uint>.write = new Action<NetworkWriter, uint>(NetworkWriterExtensions.WriteUInt);
    Writer<uint?>.write = new Action<NetworkWriter, uint?>(NetworkWriterExtensions.WriteUIntNullable);
    Writer<long>.write = new Action<NetworkWriter, long>(NetworkWriterExtensions.WriteLong);
    Writer<long?>.write = new Action<NetworkWriter, long?>(NetworkWriterExtensions.WriteLongNullable);
    Writer<ulong>.write = new Action<NetworkWriter, ulong>(NetworkWriterExtensions.WriteULong);
    Writer<ulong?>.write = new Action<NetworkWriter, ulong?>(NetworkWriterExtensions.WriteULongNullable);
    Writer<float>.write = new Action<NetworkWriter, float>(NetworkWriterExtensions.WriteFloat);
    Writer<float?>.write = new Action<NetworkWriter, float?>(NetworkWriterExtensions.WriteFloatNullable);
    Writer<double>.write = new Action<NetworkWriter, double>(NetworkWriterExtensions.WriteDouble);
    Writer<double?>.write = new Action<NetworkWriter, double?>(NetworkWriterExtensions.WriteDoubleNullable);
    Writer<Decimal>.write = new Action<NetworkWriter, Decimal>(NetworkWriterExtensions.WriteDecimal);
    Writer<Decimal?>.write = new Action<NetworkWriter, Decimal?>(NetworkWriterExtensions.WriteDecimalNullable);
    Writer<string>.write = new Action<NetworkWriter, string>(NetworkWriterExtensions.WriteString);
    Writer<ArraySegment<byte>>.write = new Action<NetworkWriter, ArraySegment<byte>>(NetworkWriterExtensions.WriteBytesAndSizeSegment);
    Writer<byte[]>.write = new Action<NetworkWriter, byte[]>(NetworkWriterExtensions.WriteBytesAndSize);
    Writer<Vector2>.write = new Action<NetworkWriter, Vector2>(NetworkWriterExtensions.WriteVector2);
    Writer<Vector2?>.write = new Action<NetworkWriter, Vector2?>(NetworkWriterExtensions.WriteVector2Nullable);
    Writer<Vector3>.write = new Action<NetworkWriter, Vector3>(NetworkWriterExtensions.WriteVector3);
    Writer<Vector3?>.write = new Action<NetworkWriter, Vector3?>(NetworkWriterExtensions.WriteVector3Nullable);
    Writer<Vector4>.write = new Action<NetworkWriter, Vector4>(NetworkWriterExtensions.WriteVector4);
    Writer<Vector4?>.write = new Action<NetworkWriter, Vector4?>(NetworkWriterExtensions.WriteVector4Nullable);
    Writer<Vector2Int>.write = new Action<NetworkWriter, Vector2Int>(NetworkWriterExtensions.WriteVector2Int);
    Writer<Vector2Int?>.write = new Action<NetworkWriter, Vector2Int?>(NetworkWriterExtensions.WriteVector2IntNullable);
    Writer<Vector3Int>.write = new Action<NetworkWriter, Vector3Int>(NetworkWriterExtensions.WriteVector3Int);
    Writer<Vector3Int?>.write = new Action<NetworkWriter, Vector3Int?>(NetworkWriterExtensions.WriteVector3IntNullable);
    Writer<Color>.write = new Action<NetworkWriter, Color>(NetworkWriterExtensions.WriteColor);
    Writer<Color?>.write = new Action<NetworkWriter, Color?>(NetworkWriterExtensions.WriteColorNullable);
    Writer<Color32>.write = new Action<NetworkWriter, Color32>(NetworkWriterExtensions.WriteColor32);
    Writer<Color32?>.write = new Action<NetworkWriter, Color32?>(NetworkWriterExtensions.WriteColor32Nullable);
    Writer<Quaternion>.write = new Action<NetworkWriter, Quaternion>(NetworkWriterExtensions.WriteQuaternion);
    Writer<Quaternion?>.write = new Action<NetworkWriter, Quaternion?>(NetworkWriterExtensions.WriteQuaternionNullable);
    Writer<Rect>.write = new Action<NetworkWriter, Rect>(NetworkWriterExtensions.WriteRect);
    Writer<Rect?>.write = new Action<NetworkWriter, Rect?>(NetworkWriterExtensions.WriteRectNullable);
    Writer<Plane>.write = new Action<NetworkWriter, Plane>(NetworkWriterExtensions.WritePlane);
    Writer<Plane?>.write = new Action<NetworkWriter, Plane?>(NetworkWriterExtensions.WritePlaneNullable);
    Writer<Ray>.write = new Action<NetworkWriter, Ray>(NetworkWriterExtensions.WriteRay);
    Writer<Ray?>.write = new Action<NetworkWriter, Ray?>(NetworkWriterExtensions.WriteRayNullable);
    Writer<Matrix4x4>.write = new Action<NetworkWriter, Matrix4x4>(NetworkWriterExtensions.WriteMatrix4x4);
    Writer<Matrix4x4?>.write = new Action<NetworkWriter, Matrix4x4?>(NetworkWriterExtensions.WriteMatrix4x4Nullable);
    Writer<Guid>.write = new Action<NetworkWriter, Guid>(NetworkWriterExtensions.WriteGuid);
    Writer<Guid?>.write = new Action<NetworkWriter, Guid?>(NetworkWriterExtensions.WriteGuidNullable);
    Writer<NetworkIdentity>.write = new Action<NetworkWriter, NetworkIdentity>(NetworkWriterExtensions.WriteNetworkIdentity);
    Writer<NetworkBehaviour>.write = new Action<NetworkWriter, NetworkBehaviour>(NetworkWriterExtensions.WriteNetworkBehaviour);
    Writer<Transform>.write = new Action<NetworkWriter, Transform>(NetworkWriterExtensions.WriteTransform);
    Writer<GameObject>.write = new Action<NetworkWriter, GameObject>(NetworkWriterExtensions.WriteGameObject);
    Writer<Uri>.write = new Action<NetworkWriter, Uri>(NetworkWriterExtensions.WriteUri);
    Writer<Texture2D>.write = new Action<NetworkWriter, Texture2D>(NetworkWriterExtensions.WriteTexture2D);
    Writer<Sprite>.write = new Action<NetworkWriter, Sprite>(NetworkWriterExtensions.WriteSprite);
    Writer<ReadyMessage>.write = new Action<NetworkWriter, ReadyMessage>(GeneratedNetworkCode._Write_Mirror\u002EReadyMessage);
    Writer<NotReadyMessage>.write = new Action<NetworkWriter, NotReadyMessage>(GeneratedNetworkCode._Write_Mirror\u002ENotReadyMessage);
    Writer<AddPlayerMessage>.write = new Action<NetworkWriter, AddPlayerMessage>(GeneratedNetworkCode._Write_Mirror\u002EAddPlayerMessage);
    Writer<PlayerInitializedMessage>.write = new Action<NetworkWriter, PlayerInitializedMessage>(GeneratedNetworkCode._Write_Mirror\u002EPlayerInitializedMessage);
    Writer<PlayerFinishedLoadingMessage>.write = new Action<NetworkWriter, PlayerFinishedLoadingMessage>(GeneratedNetworkCode._Write_Mirror\u002EPlayerFinishedLoadingMessage);
    Writer<WorldDataMessage>.write = new Action<NetworkWriter, WorldDataMessage>(GeneratedNetworkCode._Write_Mirror\u002EWorldDataMessage);
    Writer<PlayerEnteredWorld>.write = new Action<NetworkWriter, PlayerEnteredWorld>(GeneratedNetworkCode._Write_Mirror\u002EPlayerEnteredWorld);
    Writer<SceneMessage>.write = new Action<NetworkWriter, SceneMessage>(GeneratedNetworkCode._Write_Mirror\u002ESceneMessage);
    Writer<SceneOperation>.write = new Action<NetworkWriter, SceneOperation>(GeneratedNetworkCode._Write_Mirror\u002ESceneOperation);
    Writer<CommandMessage>.write = new Action<NetworkWriter, CommandMessage>(GeneratedNetworkCode._Write_Mirror\u002ECommandMessage);
    Writer<RpcMessage>.write = new Action<NetworkWriter, RpcMessage>(GeneratedNetworkCode._Write_Mirror\u002ERpcMessage);
    Writer<SpawnMessage>.write = new Action<NetworkWriter, SpawnMessage>(GeneratedNetworkCode._Write_Mirror\u002ESpawnMessage);
    Writer<ChangeOwnerMessage>.write = new Action<NetworkWriter, ChangeOwnerMessage>(GeneratedNetworkCode._Write_Mirror\u002EChangeOwnerMessage);
    Writer<ObjectSpawnStartedMessage>.write = new Action<NetworkWriter, ObjectSpawnStartedMessage>(GeneratedNetworkCode._Write_Mirror\u002EObjectSpawnStartedMessage);
    Writer<ObjectSpawnFinishedMessage>.write = new Action<NetworkWriter, ObjectSpawnFinishedMessage>(GeneratedNetworkCode._Write_Mirror\u002EObjectSpawnFinishedMessage);
    Writer<ObjectDestroyMessage>.write = new Action<NetworkWriter, ObjectDestroyMessage>(GeneratedNetworkCode._Write_Mirror\u002EObjectDestroyMessage);
    Writer<ObjectHideMessage>.write = new Action<NetworkWriter, ObjectHideMessage>(GeneratedNetworkCode._Write_Mirror\u002EObjectHideMessage);
    Writer<EntityStateMessage>.write = new Action<NetworkWriter, EntityStateMessage>(GeneratedNetworkCode._Write_Mirror\u002EEntityStateMessage);
    Writer<NetworkPingMessage>.write = new Action<NetworkWriter, NetworkPingMessage>(GeneratedNetworkCode._Write_Mirror\u002ENetworkPingMessage);
    Writer<NetworkPongMessage>.write = new Action<NetworkWriter, NetworkPongMessage>(GeneratedNetworkCode._Write_Mirror\u002ENetworkPongMessage);
    Writer<DamageInfo>.write = new Action<NetworkWriter, DamageInfo>(GeneratedNetworkCode._Write_Wish\u002EDamageInfo);
    Writer<DamageType>.write = new Action<NetworkWriter, DamageType>(GeneratedNetworkCode._Write_Wish\u002EDamageType);
    Writer<HitType>.write = new Action<NetworkWriter, HitType>(GeneratedNetworkCode._Write_Wish\u002EHitType);
    Writer<WeaponType>.write = new Action<NetworkWriter, WeaponType>(GeneratedNetworkCode._Write_Wish\u002EWeaponType);
    Writer<Direction>.write = new Action<NetworkWriter, Direction>(GeneratedNetworkCode._Write_Direction);
    Writer<AIState>.write = new Action<NetworkWriter, AIState>(GeneratedNetworkCode._Write_Wish\u002EAIState);
    Writer<AnimalSyncData>.write = new Action<NetworkWriter, AnimalSyncData>(GeneratedNetworkCode._Write_Wish\u002EAnimalSyncData);
    Writer<MoneySource>.write = new Action<NetworkWriter, MoneySource>(GeneratedNetworkCode._Write_Wish\u002EMoneySource);
    Writer<Pickup.BounceAnimation>.write = new Action<NetworkWriter, Pickup.BounceAnimation>(GeneratedNetworkCode._Write_Wish\u002EPickup\u002FBounceAnimation);
    Reader<byte>.read = new Func<NetworkReader, byte>(NetworkReaderExtensions.ReadByte);
    Reader<byte?>.read = new Func<NetworkReader, byte?>(NetworkReaderExtensions.ReadByteNullable);
    Reader<sbyte>.read = new Func<NetworkReader, sbyte>(NetworkReaderExtensions.ReadSByte);
    Reader<sbyte?>.read = new Func<NetworkReader, sbyte?>(NetworkReaderExtensions.ReadSByteNullable);
    Reader<char>.read = new Func<NetworkReader, char>(NetworkReaderExtensions.ReadChar);
    Reader<char?>.read = new Func<NetworkReader, char?>(NetworkReaderExtensions.ReadCharNullable);
    Reader<bool>.read = new Func<NetworkReader, bool>(NetworkReaderExtensions.ReadBool);
    Reader<bool?>.read = new Func<NetworkReader, bool?>(NetworkReaderExtensions.ReadBoolNullable);
    Reader<short>.read = new Func<NetworkReader, short>(NetworkReaderExtensions.ReadShort);
    Reader<short?>.read = new Func<NetworkReader, short?>(NetworkReaderExtensions.ReadShortNullable);
    Reader<ushort>.read = new Func<NetworkReader, ushort>(NetworkReaderExtensions.ReadUShort);
    Reader<ushort?>.read = new Func<NetworkReader, ushort?>(NetworkReaderExtensions.ReadUShortNullable);
    Reader<int>.read = new Func<NetworkReader, int>(NetworkReaderExtensions.ReadInt);
    Reader<int?>.read = new Func<NetworkReader, int?>(NetworkReaderExtensions.ReadIntNullable);
    Reader<uint>.read = new Func<NetworkReader, uint>(NetworkReaderExtensions.ReadUInt);
    Reader<uint?>.read = new Func<NetworkReader, uint?>(NetworkReaderExtensions.ReadUIntNullable);
    Reader<long>.read = new Func<NetworkReader, long>(NetworkReaderExtensions.ReadLong);
    Reader<long?>.read = new Func<NetworkReader, long?>(NetworkReaderExtensions.ReadLongNullable);
    Reader<ulong>.read = new Func<NetworkReader, ulong>(NetworkReaderExtensions.ReadULong);
    Reader<ulong?>.read = new Func<NetworkReader, ulong?>(NetworkReaderExtensions.ReadULongNullable);
    Reader<float>.read = new Func<NetworkReader, float>(NetworkReaderExtensions.ReadFloat);
    Reader<float?>.read = new Func<NetworkReader, float?>(NetworkReaderExtensions.ReadFloatNullable);
    Reader<double>.read = new Func<NetworkReader, double>(NetworkReaderExtensions.ReadDouble);
    Reader<double?>.read = new Func<NetworkReader, double?>(NetworkReaderExtensions.ReadDoubleNullable);
    Reader<Decimal>.read = new Func<NetworkReader, Decimal>(NetworkReaderExtensions.ReadDecimal);
    Reader<Decimal?>.read = new Func<NetworkReader, Decimal?>(NetworkReaderExtensions.ReadDecimalNullable);
    Reader<string>.read = new Func<NetworkReader, string>(NetworkReaderExtensions.ReadString);
    Reader<byte[]>.read = new Func<NetworkReader, byte[]>(NetworkReaderExtensions.ReadBytesAndSize);
    Reader<ArraySegment<byte>>.read = new Func<NetworkReader, ArraySegment<byte>>(NetworkReaderExtensions.ReadBytesAndSizeSegment);
    Reader<Vector2>.read = new Func<NetworkReader, Vector2>(NetworkReaderExtensions.ReadVector2);
    Reader<Vector2?>.read = new Func<NetworkReader, Vector2?>(NetworkReaderExtensions.ReadVector2Nullable);
    Reader<Vector3>.read = new Func<NetworkReader, Vector3>(NetworkReaderExtensions.ReadVector3);
    Reader<Vector3?>.read = new Func<NetworkReader, Vector3?>(NetworkReaderExtensions.ReadVector3Nullable);
    Reader<Vector4>.read = new Func<NetworkReader, Vector4>(NetworkReaderExtensions.ReadVector4);
    Reader<Vector4?>.read = new Func<NetworkReader, Vector4?>(NetworkReaderExtensions.ReadVector4Nullable);
    Reader<Vector2Int>.read = new Func<NetworkReader, Vector2Int>(NetworkReaderExtensions.ReadVector2Int);
    Reader<Vector2Int?>.read = new Func<NetworkReader, Vector2Int?>(NetworkReaderExtensions.ReadVector2IntNullable);
    Reader<Vector3Int>.read = new Func<NetworkReader, Vector3Int>(NetworkReaderExtensions.ReadVector3Int);
    Reader<Vector3Int?>.read = new Func<NetworkReader, Vector3Int?>(NetworkReaderExtensions.ReadVector3IntNullable);
    Reader<Color>.read = new Func<NetworkReader, Color>(NetworkReaderExtensions.ReadColor);
    Reader<Color?>.read = new Func<NetworkReader, Color?>(NetworkReaderExtensions.ReadColorNullable);
    Reader<Color32>.read = new Func<NetworkReader, Color32>(NetworkReaderExtensions.ReadColor32);
    Reader<Color32?>.read = new Func<NetworkReader, Color32?>(NetworkReaderExtensions.ReadColor32Nullable);
    Reader<Quaternion>.read = new Func<NetworkReader, Quaternion>(NetworkReaderExtensions.ReadQuaternion);
    Reader<Quaternion?>.read = new Func<NetworkReader, Quaternion?>(NetworkReaderExtensions.ReadQuaternionNullable);
    Reader<Rect>.read = new Func<NetworkReader, Rect>(NetworkReaderExtensions.ReadRect);
    Reader<Rect?>.read = new Func<NetworkReader, Rect?>(NetworkReaderExtensions.ReadRectNullable);
    Reader<Plane>.read = new Func<NetworkReader, Plane>(NetworkReaderExtensions.ReadPlane);
    Reader<Plane?>.read = new Func<NetworkReader, Plane?>(NetworkReaderExtensions.ReadPlaneNullable);
    Reader<Ray>.read = new Func<NetworkReader, Ray>(NetworkReaderExtensions.ReadRay);
    Reader<Ray?>.read = new Func<NetworkReader, Ray?>(NetworkReaderExtensions.ReadRayNullable);
    Reader<Matrix4x4>.read = new Func<NetworkReader, Matrix4x4>(NetworkReaderExtensions.ReadMatrix4x4);
    Reader<Matrix4x4?>.read = new Func<NetworkReader, Matrix4x4?>(NetworkReaderExtensions.ReadMatrix4x4Nullable);
    Reader<Guid>.read = new Func<NetworkReader, Guid>(NetworkReaderExtensions.ReadGuid);
    Reader<Guid?>.read = new Func<NetworkReader, Guid?>(NetworkReaderExtensions.ReadGuidNullable);
    Reader<NetworkIdentity>.read = new Func<NetworkReader, NetworkIdentity>(NetworkReaderExtensions.ReadNetworkIdentity);
    Reader<NetworkBehaviour>.read = new Func<NetworkReader, NetworkBehaviour>(NetworkReaderExtensions.ReadNetworkBehaviour);
    Reader<NetworkBehaviour.NetworkBehaviourSyncVar>.read = new Func<NetworkReader, NetworkBehaviour.NetworkBehaviourSyncVar>(NetworkReaderExtensions.ReadNetworkBehaviourSyncVar);
    Reader<Transform>.read = new Func<NetworkReader, Transform>(NetworkReaderExtensions.ReadTransform);
    Reader<GameObject>.read = new Func<NetworkReader, GameObject>(NetworkReaderExtensions.ReadGameObject);
    Reader<Uri>.read = new Func<NetworkReader, Uri>(NetworkReaderExtensions.ReadUri);
    Reader<Texture2D>.read = new Func<NetworkReader, Texture2D>(NetworkReaderExtensions.ReadTexture2D);
    Reader<Sprite>.read = new Func<NetworkReader, Sprite>(NetworkReaderExtensions.ReadSprite);
    Reader<ReadyMessage>.read = new Func<NetworkReader, ReadyMessage>(GeneratedNetworkCode._Read_Mirror\u002EReadyMessage);
    Reader<NotReadyMessage>.read = new Func<NetworkReader, NotReadyMessage>(GeneratedNetworkCode._Read_Mirror\u002ENotReadyMessage);
    Reader<AddPlayerMessage>.read = new Func<NetworkReader, AddPlayerMessage>(GeneratedNetworkCode._Read_Mirror\u002EAddPlayerMessage);
    Reader<PlayerInitializedMessage>.read = new Func<NetworkReader, PlayerInitializedMessage>(GeneratedNetworkCode._Read_Mirror\u002EPlayerInitializedMessage);
    Reader<PlayerFinishedLoadingMessage>.read = new Func<NetworkReader, PlayerFinishedLoadingMessage>(GeneratedNetworkCode._Read_Mirror\u002EPlayerFinishedLoadingMessage);
    Reader<WorldDataMessage>.read = new Func<NetworkReader, WorldDataMessage>(GeneratedNetworkCode._Read_Mirror\u002EWorldDataMessage);
    Reader<PlayerEnteredWorld>.read = new Func<NetworkReader, PlayerEnteredWorld>(GeneratedNetworkCode._Read_Mirror\u002EPlayerEnteredWorld);
    Reader<SceneMessage>.read = new Func<NetworkReader, SceneMessage>(GeneratedNetworkCode._Read_Mirror\u002ESceneMessage);
    Reader<SceneOperation>.read = new Func<NetworkReader, SceneOperation>(GeneratedNetworkCode._Read_Mirror\u002ESceneOperation);
    Reader<CommandMessage>.read = new Func<NetworkReader, CommandMessage>(GeneratedNetworkCode._Read_Mirror\u002ECommandMessage);
    Reader<RpcMessage>.read = new Func<NetworkReader, RpcMessage>(GeneratedNetworkCode._Read_Mirror\u002ERpcMessage);
    Reader<SpawnMessage>.read = new Func<NetworkReader, SpawnMessage>(GeneratedNetworkCode._Read_Mirror\u002ESpawnMessage);
    Reader<ChangeOwnerMessage>.read = new Func<NetworkReader, ChangeOwnerMessage>(GeneratedNetworkCode._Read_Mirror\u002EChangeOwnerMessage);
    Reader<ObjectSpawnStartedMessage>.read = new Func<NetworkReader, ObjectSpawnStartedMessage>(GeneratedNetworkCode._Read_Mirror\u002EObjectSpawnStartedMessage);
    Reader<ObjectSpawnFinishedMessage>.read = new Func<NetworkReader, ObjectSpawnFinishedMessage>(GeneratedNetworkCode._Read_Mirror\u002EObjectSpawnFinishedMessage);
    Reader<ObjectDestroyMessage>.read = new Func<NetworkReader, ObjectDestroyMessage>(GeneratedNetworkCode._Read_Mirror\u002EObjectDestroyMessage);
    Reader<ObjectHideMessage>.read = new Func<NetworkReader, ObjectHideMessage>(GeneratedNetworkCode._Read_Mirror\u002EObjectHideMessage);
    Reader<EntityStateMessage>.read = new Func<NetworkReader, EntityStateMessage>(GeneratedNetworkCode._Read_Mirror\u002EEntityStateMessage);
    Reader<NetworkPingMessage>.read = new Func<NetworkReader, NetworkPingMessage>(GeneratedNetworkCode._Read_Mirror\u002ENetworkPingMessage);
    Reader<NetworkPongMessage>.read = new Func<NetworkReader, NetworkPongMessage>(GeneratedNetworkCode._Read_Mirror\u002ENetworkPongMessage);
    Reader<DamageInfo>.read = new Func<NetworkReader, DamageInfo>(GeneratedNetworkCode._Read_Wish\u002EDamageInfo);
    Reader<DamageType>.read = new Func<NetworkReader, DamageType>(GeneratedNetworkCode._Read_Wish\u002EDamageType);
    Reader<HitType>.read = new Func<NetworkReader, HitType>(GeneratedNetworkCode._Read_Wish\u002EHitType);
    Reader<WeaponType>.read = new Func<NetworkReader, WeaponType>(GeneratedNetworkCode._Read_Wish\u002EWeaponType);
    Reader<Direction>.read = new Func<NetworkReader, Direction>(GeneratedNetworkCode._Read_Direction);
    Reader<AIState>.read = new Func<NetworkReader, AIState>(GeneratedNetworkCode._Read_Wish\u002EAIState);
    Reader<AnimalSyncData>.read = new Func<NetworkReader, AnimalSyncData>(GeneratedNetworkCode._Read_Wish\u002EAnimalSyncData);
    Reader<MoneySource>.read = new Func<NetworkReader, MoneySource>(GeneratedNetworkCode._Read_Wish\u002EMoneySource);
    Reader<Pickup.BounceAnimation>.read = new Func<NetworkReader, Pickup.BounceAnimation>(GeneratedNetworkCode._Read_Wish\u002EPickup\u002FBounceAnimation);
  }
}
